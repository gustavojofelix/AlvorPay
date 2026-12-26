using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application.Reviews;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class CloseReviewEndpoint(CloseReviewHandler handler) : Endpoint<CloseReviewRequest>
{
    public override void Configure()
    {
        Post("admin/reviews/{id:guid}/closing");
        Permissions(PlatformPermissions.ReviewsWrite);
        Summary(summary =>
        {
            summary.Summary = "Close a review with an explanation";
            summary.Description = "It never changes the payment, whose status follows the provider only.";
        });
    }

    public override async Task HandleAsync(CloseReviewRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.HandleAsync(
            new CloseReview(
                req.Id, req.Resolution!, Actor.User(User.GetUserId(), HttpContext.GetClientAddress())),
            ct)).ToHttpResult());
}
