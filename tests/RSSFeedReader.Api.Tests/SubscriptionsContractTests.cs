using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Tests;

public class SubscriptionsContractTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;

    public SubscriptionsContractTests(WebApplicationFactory<Program> factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_valid_address_returns_created()
    {
        var response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest("https://example.com/feed.xml"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var subscription = await response.Content.ReadFromJsonAsync<Subscription>();
        Assert.Equal("https://example.com/feed.xml", subscription?.Address);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-url")]
    [InlineData("ftp://example.com/feed.xml")]
    public async Task Post_invalid_address_returns_bad_request(string address)
    {
        var response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest(address));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_duplicate_address_returns_conflict()
    {
        await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest("https://example.com/duplicate.xml"));

        var response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest("https://example.com/duplicate.xml"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Get_empty_and_populated_states()
    {
        await using var isolatedFactory =
            new WebApplicationFactory<Program>();
        using var isolatedClient = isolatedFactory.CreateClient();

        var emptyResponse = await isolatedClient.GetAsync("/api/subscriptions");
        Assert.Equal(HttpStatusCode.OK, emptyResponse.StatusCode);
        var emptySubscriptions =
            await emptyResponse.Content.ReadFromJsonAsync<Subscription[]>();
        Assert.Empty(emptySubscriptions ?? []);

        await isolatedClient.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest("https://example.com/list.xml"));

        var populatedResponse = await isolatedClient.GetAsync("/api/subscriptions");
        Assert.Equal(HttpStatusCode.OK, populatedResponse.StatusCode);
        var populatedSubscriptions =
            await populatedResponse.Content.ReadFromJsonAsync<Subscription[]>();
        Assert.Contains(
            populatedSubscriptions ?? [],
            subscription =>
                subscription.Address == "https://example.com/list.xml");
    }
}
