using System.Collections.Concurrent;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly Lock subscriptionsLock = new();
    private readonly ConcurrentQueue<Subscription> subscriptions = new();

    public IReadOnlyCollection<Subscription> GetAll() => subscriptions.ToArray();

    public Subscription Add(string address)
    {
        var normalizedAddress = address?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedAddress)
            || !Uri.TryCreate(normalizedAddress, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidSubscriptionAddressException(
                "Enter a valid HTTP or HTTPS address.");
        }

        lock (subscriptionsLock)
        {
            if (subscriptions.Any(subscription =>
                string.Equals(subscription.Address, normalizedAddress, StringComparison.Ordinal)))
            {
                throw new DuplicateSubscriptionException(
                    "This subscription has already been added.");
            }

            var subscription = new Subscription(normalizedAddress);
            subscriptions.Enqueue(subscription);
            return subscription;
        }
    }
}
