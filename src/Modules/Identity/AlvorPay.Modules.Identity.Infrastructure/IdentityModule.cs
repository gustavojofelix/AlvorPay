using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Application.Accounts;
using AlvorPay.Modules.Identity.Application.SignIn;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Identity.Infrastructure.Access;
using AlvorPay.Modules.Identity.Infrastructure.Email;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using IdentityOptions = AlvorPay.Modules.Identity.Application.IdentityOptions;

namespace AlvorPay.Modules.Identity.Infrastructure;

public static class IdentityModule
{
    private const int MinPasswordLength = 12;

    /// <summary>Users, memberships and invitations, which every host may use.</summary>
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        IdentityOptions options = new();
        configuration.GetSection(IdentityOptions.SectionName).Bind(options);
        services.AddSingleton(options);
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<IdentityDbContext>(IdentityDbContext.SchemaName);
        services.AddScoped<IIdentityStore, IdentityStore>();
        services.AddSingleton<IMerchantAccess, ScopedMerchantAccess>();
        services.AddScoped<InvitationHandler>();
        services.AddScoped<IOwnerInvitations, OwnerInvitations>();
        services.AddScoped<MemberAdministration>();
        services.AddScoped<UserAdministration>();
        return services;
    }

    /// <summary>Signing in, which only the API does.</summary>
    /// <exception cref="InvalidOperationException">A setting is missing or unsafe for production.</exception>
    public static IServiceCollection AddIdentitySignIn(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        IdentityOptions options = new();
        configuration.GetSection(IdentityOptions.SectionName).Bind(options);
        AuthenticatorCodes.Validate(options);
        if (environment.IsProduction() && !options.RequireSecondFactor)
        {
            throw new InvalidOperationException("Production needs Identity:RequireSecondFactor.");
        }

        services.AddIdentityCore<User>(identity =>
        {
            identity.Password.RequiredLength = MinPasswordLength;
            identity.Password.RequireDigit = false;
            identity.Password.RequireLowercase = false;
            identity.Password.RequireUppercase = false;
            identity.Password.RequireNonAlphanumeric = false;
        })
            .AddUserStore<UserStore>()
            .AddPasswordValidator<CommonPasswordValidator>();
        // It would look for users by name, which our own store and a unique index already cover.
        services.RemoveAll<IUserValidator<User>>();
        services.AddScoped<IPasswords, Passwords>();
        services.AddSingleton<IAuthenticatorCodes, AuthenticatorCodes>();
        services.AddScoped<SignInHandler>();
        services.AddScoped<SecondFactorHandler>();
        services.AddScoped<SignOutHandler>();
        services.AddScoped<SessionAuthenticator>();
        services.AddSingleton<ISessionAuthenticator, ScopedSessionAuthenticator>();
        services.AddScoped<PasswordHandler>();
        services.AddScoped<ProfileHandler>();
        return services;
    }

    /// <summary>Sending emails, which only the worker does.</summary>
    /// <exception cref="InvalidOperationException">A setting is missing or unsafe for production.</exception>
    public static IServiceCollection AddIdentityEmails(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                email => email.UseTls || !environment.IsProduction(),
                "Production needs Email:UseTls, because the emails contain sign-in links.")
            .ValidateOnStart();
        IConfigurationSection identity = configuration.GetSection(IdentityOptions.SectionName);
        RequirePortalAddress(identity[nameof(IdentityOptions.PortalUrl)], nameof(IdentityOptions.PortalUrl), environment);
        if (identity[nameof(IdentityOptions.AdminPortalUrl)] is { Length: > 0 } adminPortalUrl)
        {
            RequirePortalAddress(adminPortalUrl, nameof(IdentityOptions.AdminPortalUrl), environment);
        }

        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddSingleton<EmailLinkProcessor>();
        return services;
    }

    public static IServiceCollection AddIdentityProcessing(this IServiceCollection services) =>
        services.AddHostedService<EmailLinkWorker>();

    private static void RequirePortalAddress(string? url, string setting, IHostEnvironment environment)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? address)
            || (environment.IsProduction() && address.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException($"Identity:{setting} needs the address of the portal, with https.");
        }
    }
}
