namespace Backend.Contracts.ApiRequestTypes.DataEndpoint;

public sealed class ApiDataRequest
{
    public string? LongUrl { get; set; }
    public DateTimeOffset? ExpiryDate { get; set; } = null;
    public string? Alias { get; set; }
}
