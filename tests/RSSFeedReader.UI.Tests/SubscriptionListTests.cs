using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Models;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Tests;

public class SubscriptionListTests : BunitContext
{
    [Fact]
    public void Empty_state_is_rendered()
    {
        Services.AddSingleton<ISubscriptionApi>(new FakeSubscriptionApi());

        var cut = Render<Subscriptions>();

        Assert.Contains("No subscriptions have been added.", cut.Markup);
    }

    [Fact]
    public void Populated_state_is_rendered()
    {
        Services.AddSingleton<ISubscriptionApi>(new FakeSubscriptionApi(
            [new Subscription("https://example.com/feed.xml")]));

        var cut = Render<Subscriptions>();

        Assert.Contains("https://example.com/feed.xml", cut.Markup);
        Assert.DoesNotContain("No subscriptions have been added.", cut.Markup);
    }

    [Fact]
    public void Successful_add_refreshes_the_rendered_list()
    {
        var api = new FakeSubscriptionApi();
        Services.AddSingleton<ISubscriptionApi>(api);
        var cut = Render<Subscriptions>();

        cut.Find("#subscription-address").Change("https://example.com/feed.xml");
        cut.Find("form").Submit();

        Assert.Contains("https://example.com/feed.xml", cut.Markup);
    }

    [Fact]
    public void Page_exposes_no_removal_persistence_or_feed_controls()
    {
        Services.AddSingleton<ISubscriptionApi>(new FakeSubscriptionApi());

        var cut = Render<Subscriptions>();

        Assert.DoesNotContain("Remove", cut.Markup);
        Assert.DoesNotContain("Refresh", cut.Markup);
        Assert.DoesNotContain("Fetch", cut.Markup);
    }

    private sealed class FakeSubscriptionApi(
        IReadOnlyCollection<Subscription>? initialSubscriptions = null) : ISubscriptionApi
    {
        private readonly List<Subscription> subscriptions =
            initialSubscriptions?.ToList() ?? [];

        public Task<IReadOnlyCollection<Subscription>> GetSubscriptionsAsync() =>
            Task.FromResult<IReadOnlyCollection<Subscription>>(subscriptions);

        public Task<SubscriptionResult> AddSubscriptionAsync(string address)
        {
            subscriptions.Add(new Subscription(address));
            return Task.FromResult(
                new SubscriptionResult(true, "Subscription added."));
        }
    }
}
