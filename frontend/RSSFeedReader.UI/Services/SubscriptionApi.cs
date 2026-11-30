using System.Net;
using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApi(HttpClient httpClient) : ISubscriptionApi
{
    public async Task<IReadOnlyCollection<Subscription>> GetSubscriptionsAsync()
    {
        var subscriptions = await httpClient.GetFromJsonAsync<Subscription[]>("subscriptions");
        return subscriptions ?? [];
    }

    public async Task<SubscriptionResult> AddSubscriptionAsync(string address)
    {
        var response = await httpClient.PostAsJsonAsync(
            "subscriptions",
            new { address });

        if (response.IsSuccessStatusCode)
        {
            return new SubscriptionResult(true, "Subscription added.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return new SubscriptionResult(
                false,
                "This subscription has already been added.");
        }

        return new SubscriptionResult(
            false,
            "Enter a valid HTTP or HTTPS address.");
    }
}
