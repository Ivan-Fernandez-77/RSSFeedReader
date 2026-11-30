namespace RSSFeedReader.Api.Services;

public sealed class InvalidSubscriptionAddressException(string message) : ArgumentException(message);

public sealed class DuplicateSubscriptionException(string message) : InvalidOperationException(message);
