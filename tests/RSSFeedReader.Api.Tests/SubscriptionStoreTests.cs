using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public class SubscriptionStoreTests
{
    [Theory]
    [InlineData("")]
    [InlineData("not-a-url")]
    [InlineData("ftp://example.com/feed.xml")]
    public void Add_rejects_empty_malformed_or_non_http_address(string address)
    {
        var store = new SubscriptionStore();

        Assert.Throws<InvalidSubscriptionAddressException>(() => store.Add(address));
        Assert.Empty(store.GetAll());
    }

    [Fact]
    public void Add_accepts_unique_http_or_https_address()
    {
        var store = new SubscriptionStore();

        var subscription = store.Add("https://example.com/feed.xml");

        Assert.Equal("https://example.com/feed.xml", subscription.Address);
        Assert.Single(store.GetAll());
    }

    [Fact]
    public void Add_rejects_exact_duplicate()
    {
        var store = new SubscriptionStore();
        store.Add("https://example.com/feed.xml");

        Assert.Throws<DuplicateSubscriptionException>(() =>
            store.Add("https://example.com/feed.xml"));
        Assert.Single(store.GetAll());
    }

    [Fact]
    public void New_store_starts_empty()
    {
        var store = new SubscriptionStore();

        Assert.Empty(store.GetAll());
    }
}
