namespace D365.Client;

public class D365ClientOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Seconds before token expiry at which a refresh is triggered. Defaults to 60.
    /// </summary>
    public int TokenRefreshBufferSeconds { get; set; } = 60;
}
