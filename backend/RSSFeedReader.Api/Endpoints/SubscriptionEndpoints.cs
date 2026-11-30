using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Endpoints;

public static class SubscriptionEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/subscriptions", (SubscriptionStore store) =>
            Results.Ok(store.GetAll()));

        endpoints.MapPost(
            "/api/subscriptions",
            (AddSubscriptionRequest request, SubscriptionStore store) =>
            {
                try
                {
                    var subscription = store.Add(request.Address);
                    return Results.Created("/api/subscriptions", subscription);
                }
                catch (InvalidSubscriptionAddressException exception)
                {
                    return Results.BadRequest(new { message = exception.Message });
                }
                catch (DuplicateSubscriptionException exception)
                {
                    return Results.Conflict(new { message = exception.Message });
                }
            });

        return endpoints;
    }
}
