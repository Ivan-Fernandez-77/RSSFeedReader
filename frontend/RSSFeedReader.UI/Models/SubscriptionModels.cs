namespace RSSFeedReader.UI.Models;

public sealed record Subscription(string Address);

public sealed record SubscriptionResult(bool Succeeded, string Message);
