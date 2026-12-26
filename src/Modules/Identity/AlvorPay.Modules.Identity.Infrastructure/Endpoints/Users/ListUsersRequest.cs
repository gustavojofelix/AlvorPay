using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ListUsersRequest : PageRequest
{
    /// <summary>The whole address.</summary>
    public string? Email { get; set; }

    /// <summary>Only Alvor staff.</summary>
    public bool? Staff { get; set; }
}
