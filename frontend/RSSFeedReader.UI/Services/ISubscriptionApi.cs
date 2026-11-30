using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public interface ISubscriptionApi
{
    Task<IReadOnlyCollection<Subscription>> GetSubscriptionsAsync();
    Task<SubscriptionResult> AddSubscriptionAsync(string address);
}
