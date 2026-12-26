using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Admin;

/// <summary>Prepares a new sandbox for its first payment. It uses the ordinary commands, so everything is audited.</summary>
internal static class DemoData
{
    private const string MerchantName = "Demo merchant";

    private static readonly Error SandboxOnly =
        new("SANDBOX_ONLY", "Demo data belongs in a sandbox only.", ErrorType.BusinessRule);

    private static readonly Error AlreadySeeded =
        new("ALREADY_SEEDED", $"'{MerchantName}' already exists.", ErrorType.Conflict);

    public static async Task<Result<string>> SeedAsync(
        IServiceProvider services,
        CredentialEnvironment environment,
        string email,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (environment != CredentialEnvironment.Sandbox)
        {
            return Result.Failure<string>(SandboxOnly);
        }

        if (await services.GetRequiredService<MerchantsDbContext>().Merchants
            .AnyAsync(merchant => merchant.Name == MerchantName, cancellationToken))
        {
            return Result.Failure<string>(AlreadySeeded);
        }

        // First, because a wrong email address is the likeliest mistake.
        InvitationHandler invitations = services.GetRequiredService<InvitationHandler>();
        Result<Guid> staff = await invitations.InviteStaffAsync(
            "Demo user", email, StaffRole.Administrator, actor, cancellationToken);
        if (!staff.IsSuccess)
        {
            return Result.Failure<string>(staff.Error);
        }

        Guid merchantId = Require(await services.GetRequiredService<RegisterMerchantHandler>()
            .HandleAsync(new RegisterMerchant(MerchantName, actor), cancellationToken));
        foreach (string method in new[] { "MPESA", "EMOLA" })
        {
            Result enabled = await services.GetRequiredService<ChangePaymentMethodHandler>().HandleAsync(
                new ChangePaymentMethod(merchantId, method, IsEnabled: true, actor), cancellationToken);
            if (!enabled.IsSuccess)
            {
                return Result.Failure<string>(enabled.Error);
            }
        }

        Guid applicationId = Require(await services.GetRequiredService<RegisterApplicationHandler>()
            .HandleAsync(new RegisterApplication(merchantId, "Demo application", actor), cancellationToken));
        IssuedCredential credential = Require(await services.GetRequiredService<IssueCredentialHandler>()
            .HandleAsync(new IssueCredential(applicationId, environment, actor), cancellationToken));
        Require(await invitations.InviteMemberAsync(
            merchantId, "Demo user", email, MerchantRole.Owner, inviterRole: null, actor, cancellationToken));
        return Result.Success(
            $"""
            Merchant ID:    {merchantId}
            Application ID: {applicationId}
            API key:        {credential.Key.Reveal()}
            Store the key now. It cannot be shown again. The invitation is sent once the worker runs.
            """);
    }

    private static T Require<T>(Result<T> result) => result.IsSuccess
        ? result.Value
        : throw new InvalidOperationException($"{result.Error.Code}: {result.Error.Description}");
}
