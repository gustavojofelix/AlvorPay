<#
.SYNOPSIS
    Runs all of AlvorPay in containers on this computer, with demo data.
.DESCRIPTION
    Creates .env with random passwords if it does not exist, builds and starts every container, then adds a
    demo merchant with sample payments. Run it again at any time: it rebuilds what changed and keeps the data.
    Payments are simulated. For local use only.
.PARAMETER Email
    The demo user, who is both Alvor staff and the owner of the demo merchant. No email leaves this computer.
.PARAMETER Reset
    Deletes the local database and message queue first, then starts with new demo data. Keeps .env.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File deploy\run-local.ps1
#>
[CmdletBinding()]
param(
    [string] $Email = 'demo@example.com',
    [switch] $Reset
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$Root = Split-Path -Parent $PSScriptRoot
$EnvFile = Join-Path $Root '.env'
$ComposeArguments = @(
    'compose', '--env-file', $EnvFile, '-f', (Join-Path $PSScriptRoot 'compose.yaml'),
    '--profile', 'app', '--profile', 'web')
$WebPorts = [ordered]@{
    MERCHANT_PORTAL_PORT  = 4200
    DEVELOPER_PORTAL_PORT = 4201
    ADMIN_PORTAL_PORT     = 4202
    CHECKOUT_PORT         = 4203
}
$FixedPorts = 1025, 5080, 5081, 5672, 8025, 15672
$Api = 'http://localhost:5080/api/v1'

function Write-Step([string] $Text) { Write-Host "`n==> $Text" -ForegroundColor Cyan }

function Invoke-Compose([string[]] $Arguments) {
    & docker @ComposeArguments @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "'docker compose $($Arguments -join ' ')' failed. The messages above say why."
    }
}

function New-Secret([int] $Bytes) {
    $buffer = New-Object byte[] $Bytes
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $random.GetBytes($buffer) } finally { $random.Dispose() }
    return $buffer
}

function New-Password { -join (New-Secret 24 | ForEach-Object { $_.ToString('x2') }) }

# Any address counts: a server on [::1] would answer "localhost" before the container does.
function Test-PortInUse([int] $Port) {
    [bool](Get-NetTCPConnection -State Listen -LocalPort $Port -ErrorAction SilentlyContinue)
}

function Read-EnvFile {
    $values = @{}
    foreach ($line in [IO.File]::ReadAllLines($EnvFile)) {
        if ($line -match '^(\w+)=(.*)$') { $values[$Matches[1]] = $Matches[2].Trim().Trim('"') }
    }
    return $values
}

function New-EnvFile {
    $text = [IO.File]::ReadAllText((Join-Path $Root '.env.example'))
    $text = $text.Replace('replace-with-another-local-password', (New-Password))
    $text = $text.Replace('replace-with-local-password', (New-Password))
    $text = $text.Replace('replace-with-local-secret', (New-Password))
    # Each encryption key must be different.
    $text = [regex]::Replace($text, 'replace-with-generated-key', { [Convert]::ToBase64String([byte[]](New-Secret 32)) })

    foreach ($name in $WebPorts.Keys) {
        $port = $WebPorts[$name]
        while (Test-PortInUse $port) { $port += 10 }
        if ($port -ne $WebPorts[$name]) {
            Write-Host "Port $($WebPorts[$name]) is in use, so $name is $port."
        }
        $text = $text.Replace("# $name=$($WebPorts[$name])", "$name=$port")
        $text = $text.Replace("http://localhost:$($WebPorts[$name])", "http://localhost:$port")
    }
    [IO.File]::WriteAllText($EnvFile, $text, (New-Object Text.UTF8Encoding $false))
}

function Assert-PortsFree([int[]] $Ports) {
    $published = (& docker ps --filter 'label=com.docker.compose.project=alvorpay' --format '{{.Ports}}') -join ' '
    $own = @([regex]::Matches($published, ':(\d+)->') | ForEach-Object { [int] $_.Groups[1].Value })
    $busy = @($Ports | Where-Object { $own -notcontains $_ -and (Test-PortInUse $_) })
    if ($busy.Count -gt 0) {
        throw "Another program uses port $($busy -join ', '). Stop it, or change the web and PostgreSQL ports in .env."
    }
}

# Returns the API key, or nothing when the demo data already exists.
function Add-DemoMerchant {
    # The admin program writes problems to standard error, which would otherwise stop the script.
    $ErrorActionPreference = 'Continue'
    $output = (& docker @ComposeArguments run --rm --no-deps admin seed-demo $Email 2>&1 |
        ForEach-Object { "$_" }) -join "`n"
    $code = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($code -eq 0 -and $output -match 'API key:\s+(\S+)') { return $Matches[1] }
    if ($output -match 'ALREADY_SEEDED') { return }
    throw "Adding the demo data failed:`n$output"
}

function Send-ApiRequest([string] $Path, [hashtable] $Body, [string] $ApiKey) {
    $headers = @{ Authorization = "Bearer $ApiKey"; 'Idempotency-Key' = [Guid]::NewGuid().ToString() }
    Invoke-RestMethod -Method Post -Uri "$Api$Path" -Headers $headers -ContentType 'application/json' `
        -Body ($Body | ConvertTo-Json)
}

# The end of the phone number chooses the result. See docs/integrations/mock-provider.md.
function Add-SamplePayments([string] $ApiKey) {
    $samples = @(
        @{ Method = 'MPESA'; Phone = '258841234567'; Amount = 150000 }
        @{ Method = 'EMOLA'; Phone = '258861234568'; Amount = 89950 }
        @{ Method = 'MPESA'; Phone = '258841234569'; Amount = 1250000 }
        @{ Method = 'EMOLA'; Phone = '258871234570'; Amount = 45000 }
        @{ Method = 'MPESA'; Phone = '258851234571'; Amount = 320000 }
        @{ Method = 'MPESA'; Phone = '258841234001'; Amount = 75000 }   # fails: too little money
        @{ Method = 'EMOLA'; Phone = '258861234001'; Amount = 510000 }  # fails: too little money
        @{ Method = 'MPESA'; Phone = '258841234005'; Amount = 60000 }   # stays without an answer
        @{ Method = 'EMOLA'; Phone = '258861234006'; Amount = 99900 }   # another amount: needs a review
        @{ Method = 'MPESA'; Phone = '258841234008'; Amount = 230000 }  # reported with a callback
    )
    $number = 1000
    $payments = foreach ($sample in $samples) {
        $number++
        Send-ApiRequest '/payments' @{
            merchantReference   = "DEMO-$number"
            amount              = $sample.Amount
            currency            = 'MZN'
            method              = $sample.Method
            customerPhoneNumber = $sample.Phone
        } $ApiKey
    }

    # Only a successful payment can be refunded, and the worker needs a moment.
    $first = $payments[0].id
    $headers = @{ Authorization = "Bearer $ApiKey" }
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ((Invoke-RestMethod -Uri "$Api/payments/$first" -Headers $headers).status -eq 'SUCCEEDED') {
            $null = Send-ApiRequest "/payments/$first/refunds" @{ amount = 50000; reason = 'Demo refund' } $ApiKey
            return
        }
        Start-Sleep -Seconds 1
    }
    Write-Warning 'The first payment did not succeed within 30 seconds, so there is no sample refund.'
}

Push-Location $Root
try {
    Write-Step 'Checking Docker'
    if (-not (Get-Command docker -ErrorAction SilentlyContinue)) { throw 'Docker is not installed.' }
    $null = & docker info --format '{{.ServerVersion}}'
    if ($LASTEXITCODE -ne 0) { throw 'Docker is not running. Start Docker Desktop and try again.' }

    if (-not (Test-Path $EnvFile)) {
        $volume = & docker volume ls -q --filter 'name=^alvorpay_postgres-data$'
        if ($volume -and -not $Reset) {
            throw 'A local database exists, but .env with its passwords is missing. Restore .env, or run this again with -Reset to delete that database.'
        }
        Write-Step 'Creating .env with random passwords'
        New-EnvFile
    }

    $settings = Read-EnvFile
    if (@($settings.Values | Where-Object { $_ -match 'replace-with-' }).Count -gt 0) {
        throw '.env still contains placeholders. Replace them, or delete the file and run this again.'
    }
    $ports = @{}
    foreach ($name in $WebPorts.Keys) {
        $ports[$name] = if ($settings[$name]) { [int] $settings[$name] } else { $WebPorts[$name] }
    }
    $postgresPort = if ($settings['POSTGRES_PORT']) { [int] $settings['POSTGRES_PORT'] } else { 5433 }

    if ($Reset) {
        Write-Step 'Deleting the local database and message queue'
        Invoke-Compose @('down', '--volumes')
    }
    Assert-PortsFree (@($ports.Values) + $postgresPort + $FixedPorts)

    Write-Step 'Building and starting the containers. The first time takes several minutes'
    Invoke-Compose @('up', '-d', '--build', '--wait')

    Write-Step 'Adding demo data'
    $apiKey = Add-DemoMerchant
    if ($apiKey) {
        # Shown before anything else can fail, because it cannot be shown again.
        Write-Host "Sandbox API key, shown only now: $apiKey" -ForegroundColor Yellow
        Add-SamplePayments $apiKey
        $checkout = Send-ApiRequest '/checkout-sessions' @{
            merchantReference = 'DEMO-CHECKOUT'
            amount            = 125000
            currency          = 'MZN'
            description       = 'Demo order'
            returnUrl         = 'https://example.com/thanks'
            cancelUrl         = 'https://example.com/basket'
        } $apiKey
    }
    else {
        Write-Host 'The demo data already exists, so nothing was added. Use -Reset to start again.'
    }

    Write-Host "`nAlvorPay is running. Payments are simulated.`n" -ForegroundColor Green
    Write-Host "  Merchant portal   http://localhost:$($ports['MERCHANT_PORTAL_PORT'])"
    Write-Host "  Developer portal  http://localhost:$($ports['DEVELOPER_PORTAL_PORT'])"
    Write-Host "  Admin portal      http://localhost:$($ports['ADMIN_PORTAL_PORT'])"
    if ($apiKey) { Write-Host "  Sample checkout   $($checkout.url)  (open for one hour)" }
    Write-Host '  API               http://localhost:5080'
    Write-Host '  Emails            http://localhost:8025'
    if ($apiKey) {
        Write-Host "`nTo sign in the first time:"
        Write-Host "  1. Open the newest email to $Email at http://localhost:8025 and follow its link."
        Write-Host '  2. Choose a password, then add the account to an authenticator app.'
        Write-Host '  The same account works in all three portals.'
    }
    Write-Host "`nTo stop, and keep the data:"
    Write-Host '  docker compose -p alvorpay stop'
}
finally {
    Pop-Location
}
