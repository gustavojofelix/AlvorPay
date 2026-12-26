using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ListUsersEndpoint(IdentityDbContext context)
    : Endpoint<ListUsersRequest, CursorPage<UserDetailsResponse>>
{
    public override void Configure()
    {
        Get("admin/users");
        Permissions(PlatformPermissions.UsersRead);
        Summary(summary => summary.Summary = "List users, newest first");
    }

    public override async Task HandleAsync(ListUsersRequest req, CancellationToken ct)
    {
        IQueryable<User> query = context.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(req.Email))
        {
            string normalized = Domain.User.NormalizeEmail(req.Email);
            query = query.Where(user => user.NormalizedEmail == normalized);
        }

        if (req.Staff is { } isStaff)
        {
            query = query.Where(user => user.StaffRole != null == isStaff);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(user => user.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<User> rows = await query.OrderByDescending(user => user.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(
            rows.ToPage(
                limit,
                user => new UserDetailsResponse(
                    user.Id,
                    user.Name,
                    user.Email,
                    UserStatus.Describe(user),
                    user.StaffRole?.ToString().ToUpperInvariant(),
                    user.IsTwoFactorEnabled,
                    user.CreatedAt),
                user => user.Id),
            ct);
    }
}
