namespace D365.MockApi.Models;

using System.Text.Json.Serialization;

public class TokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;

    [JsonPropertyName("token_type")]
    public string TokenType { get; init; } = "Bearer";

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; } = 3599;

    [JsonPropertyName("ext_expires_in")]
    public int ExtExpiresIn { get; init; } = 3599;

    [JsonPropertyName("scope")]
    public string? Scope { get; init; }
}
