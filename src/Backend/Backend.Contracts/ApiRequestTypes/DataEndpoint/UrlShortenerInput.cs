namespace Backend.Contracts.ApiRequestTypes.DataEndpoint;

public record UrlShortenerInput(string LongUrl, DateTimeOffset? ExpiryDate, string? Alias);
