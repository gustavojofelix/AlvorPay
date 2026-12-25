using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application.Reviews;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AlvorPay.Admin;

/// <summary>
/// Administrative commands for Alvor staff, used until the portal has sign-in (OD-T9). Access to the
/// database credentials is the only protection, so the audit log relies on the operating system's user name.
/// </summary>
public sealed class AdminCommands(IServiceScopeFactory scopeFactory, IOptions<ApiCredentialOptions> credentials)
{
    private const int Succeeded = 0;
    private const int Failed = 1;
    private const int WrongUsage = 2;

    private const string Usage =
        """
        Commands:
          migrate                                       Apply pending database migrations
          register-merchant <name>                      Create a merchant and print its ID
          suspend-merchant <merchant ID>                Block new payments
          activate-merchant <merchant ID>               Allow payments again
          enable-payment-method <merchant ID> <method>  Allow MPESA, EMOLA, VISA or MASTERCARD
          disable-payment-method <merchant ID> <method> Refuse new payments; existing ones continue
          register-application <merchant ID> <name>     Create an application and print its ID
          issue-credential <application ID>             Create an API key and show it once
          revoke-credential <application ID> <credential ID>
          list-payment-reviews                          Show payments that need a person to look at them
          close-payment-review <review ID> <resolution>

        """ + WebhookCommands.Usage;

    private static readonly Actor Operator = new($"admin-cli:{Environment.UserName}", Environment.MachineName);

    public async Task<int> RunAsync(
        IReadOnlyList<string> args,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        IServiceProvider services = scope.ServiceProvider;
        services.GetRequiredService<TenantContext>().UsePlatform("Administrative command");

        Result<string>? result = args switch
        {
            ["migrate"] => await MigrateAsync(services, cancellationToken),
            ["register-merchant", var name] => Text(await services.GetRequiredService<RegisterMerchantHandler>()
                .HandleAsync(new RegisterMerchant(name, Operator), cancellationToken)),
            ["suspend-merchant", var id] when Guid.TryParse(id, out Guid merchantId) =>
                await ChangeStatusAsync(services, merchantId, MerchantStatus.Suspended, cancellationToken),
            ["activate-merchant", var id] when Guid.TryParse(id, out Guid merchantId) =>
                await ChangeStatusAsync(services, merchantId, MerchantStatus.Active, cancellationToken),
            [("enable-payment-method" or "disable-payment-method") and var command, var id, var method]
                when Guid.TryParse(id, out Guid merchantId) =>
                Done(await services.GetRequiredService<ChangePaymentMethodHandler>().HandleAsync(
                    new ChangePaymentMethod(merchantId, method, command == "enable-payment-method", Operator),
                    cancellationToken)),
            ["register-application", var id, var name] when Guid.TryParse(id, out Guid merchantId) =>
                Text(await services.GetRequiredService<RegisterApplicationHandler>()
                    .HandleAsync(new RegisterApplication(merchantId, name, Operator), cancellationToken)),
            ["issue-credential", var id] when Guid.TryParse(id, out Guid applicationId) =>
                await IssueAsync(services, applicationId, cancellationToken),
            ["revoke-credential", var id, var credential] when Guid.TryParse(id, out Guid applicationId)
                && Guid.TryParse(credential, out Guid credentialId) =>
                Done(await services.GetRequiredService<RevokeCredentialHandler>().HandleAsync(
                    new RevokeCredential(applicationId, credentialId, Operator), cancellationToken)),
            ["list-payment-reviews"] => await ListReviewsAsync(services, cancellationToken),
            ["close-payment-review", var id, var resolution] when Guid.TryParse(id, out Guid reviewId) =>
                Done(await services.GetRequiredService<CloseReviewHandler>()
                    .HandleAsync(new CloseReview(reviewId, resolution, Operator), cancellationToken)),
            _ => await WebhookCommands.RunAsync(args, services, Operator, cancellationToken),
        };

        if (result is null)
        {
            await error.WriteLineAsync(Usage.AsMemory(), cancellationToken);
            return WrongUsage;
        }

        if (!result.IsSuccess)
        {
            string message = $"{result.Error.Code}: {result.Error.Description}";
            await error.WriteLineAsync(message.AsMemory(), cancellationToken);
            return Failed;
        }

        await output.WriteLineAsync(result.Value.AsMemory(), cancellationToken);
        return Succeeded;
    }

    private static async Task<Result<string>> MigrateAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        await services.GetRequiredService<MerchantsDbContext>().Database.MigrateAsync(cancellationToken);
        await services.GetRequiredService<PaymentsDbContext>().Database.MigrateAsync(cancellationToken);
        await services.GetRequiredService<WebhooksDbContext>().Database.MigrateAsync(cancellationToken);
        await services.GetRequiredService<AuditDbContext>().Database.MigrateAsync(cancellationToken);
        return Result.Success("Done");
    }

    private static async Task<Result<string>> ListReviewsAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        List<PaymentReview> reviews = await services.GetRequiredService<PaymentsDbContext>().Reviews
            .AsNoTracking()
            .Where(review => review.ClosedAt == null)
            .OrderBy(review => review.OpenedAt)
            .ToListAsync(cancellationToken);
        return Result.Success(reviews.Count == 0
            ? "No payment needs a review."
            : string.Join(Environment.NewLine, reviews.Select(review =>
                $"{review.OpenedAt:u}  review {review.Id}  payment {review.PaymentId}  {review.Reason}: {review.Details}")));
    }

    private static async Task<Result<string>> ChangeStatusAsync(
        IServiceProvider services,
        Guid merchantId,
        MerchantStatus status,
        CancellationToken cancellationToken) =>
        Done(await services.GetRequiredService<ChangeMerchantStatusHandler>()
            .HandleAsync(new ChangeMerchantStatus(merchantId, status, Operator), cancellationToken));

    private async Task<Result<string>> IssueAsync(
        IServiceProvider services,
        Guid applicationId,
        CancellationToken cancellationToken)
    {
        Result<IssuedCredential> issued = await services.GetRequiredService<IssueCredentialHandler>().HandleAsync(
            new IssueCredential(applicationId, credentials.Value.Environment!.Value, Operator),
            cancellationToken);
        return issued.IsSuccess
            ? Result.Success(
                $"""
                Credential ID: {issued.Value.CredentialId}
                API key:       {issued.Value.Key.Reveal()}
                Store the key now. It cannot be shown again.
                """)
            : Result.Failure<string>(issued.Error);
    }

    private static Result<string> Text(Result<Guid> result) =>
        result.IsSuccess ? Result.Success(result.Value.ToString()) : Result.Failure<string>(result.Error);

    internal static Result<string> Done(Result result) =>
        result.IsSuccess ? Result.Success("Done") : Result.Failure<string>(result.Error);
}
