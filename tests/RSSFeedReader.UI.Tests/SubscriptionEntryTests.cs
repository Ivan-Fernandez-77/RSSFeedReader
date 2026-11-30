using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Models;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Tests;

public class SubscriptionEntryTests : BunitContext
{
    [Fact]
    public void Valid_address_adds_subscription_and_shows_success()
    {
        var api = new FakeSubscriptionApi();
        Services.AddSingleton<ISubscriptionApi>(api);
        var cut = Render<Subscriptions>();

        cut.Find("#subscription-address").Change("https://example.com/feed.xml");
        cut.Find("form").Submit();

        Assert.Contains("https://example.com/feed.xml", api.AddedAddresses);
        Assert.Contains("added", cut.Markup, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Invalid_address_shows_validation_feedback()
    {
        var api = new FakeSubscriptionApi
        {
            AddResult = new SubscriptionResult(false, "Enter a valid HTTP or HTTPS address.")
        };
        Services.AddSingleton<ISubscriptionApi>(api);
        var cut = Render<Subscriptions>();

        cut.Find("#subscription-address").Change("not-a-url");
        cut.Find("form").Submit();

        Assert.Contains("valid HTTP or HTTPS", cut.Markup);
    }

    [Fact]
    public void Duplicate_address_shows_duplicate_feedback()
    {
        var api = new FakeSubscriptionApi
        {
            AddResult = new SubscriptionResult(false, "This subscription has already been added.")
        };
        Services.AddSingleton<ISubscriptionApi>(api);
        var cut = Render<Subscriptions>();

        cut.Find("#subscription-address").Change("https://example.com/feed.xml");
        cut.Find("form").Submit();

        Assert.Contains("already been added", cut.Markup);
    }

    private sealed class FakeSubscriptionApi : ISubscriptionApi
    {
        public List<string> AddedAddresses { get; } = [];
        public SubscriptionResult AddResult { get; init; } =
            new(true, "Subscription added.");

        public Task<IReadOnlyCollection<Subscription>> GetSubscriptionsAsync() =>
            Task.FromResult<IReadOnlyCollection<Subscription>>(Array.Empty<Subscription>());

        public Task<SubscriptionResult> AddSubscriptionAsync(string address)
        {
            AddedAddresses.Add(address);
            return Task.FromResult(AddResult);
        }
    }
}
