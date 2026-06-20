namespace D365.MockApi.Services;

using System.Text;
using System.Text.Json;
using D365.MockApi.Exceptions;
using D365.MockApi.Models;

public class MockTokenService : ITokenService
{
    private static readonly JsonSerializerOptions _serializerOptions = new() { WriteIndented = false };
    private readonly IMockStateService _stateService;

    public MockTokenService(IMockStateService stateService)
    {
        _stateService = stateService;
    }

    public TokenResponse GenerateToken(string? clientId, string? scope)
    {
        if (_stateService.ShouldFail())
        {
            _stateService.RecordCall("POST /oauth2/v2.0/token", 500);
            throw new MockFailureException("Simulated failure (FailAllCalls or FailNextCall)");
        }

        var response = new TokenResponse
        {
            AccessToken = BuildDummyJwt(clientId),
            TokenType = "Bearer",
            ExpiresIn = 3599,
            ExtExpiresIn = 3599,
            Scope = scope ?? "https://d365.dynamics.com/.default"
        };

        _stateService.RecordCall("POST /oauth2/v2.0/token", 200);
        return response;
    }

    private static string BuildDummyJwt(string? clientId)
    {
        var now = DateTimeOffset.UtcNow;

        var header = Base64UrlEncode(JsonSerializer.Serialize(
            new { alg = "RS256", typ = "JWT" }, _serializerOptions));

        var payload = Base64UrlEncode(JsonSerializer.Serialize(new
        {
            iss = "mock-sts",
            sub = clientId ?? "mock-client",
            aud = "https://d365.dynamics.com",
            iat = now.ToUnixTimeSeconds(),
            exp = now.AddHours(1).ToUnixTimeSeconds(),
            appid = clientId ?? "mock-client"
        }, _serializerOptions));

        // Signature is intentionally fake — not cryptographically valid
        var signature = Base64UrlEncode("mock-signature-not-valid");

        return $"{header}.{payload}.{signature}";
    }

    private static string Base64UrlEncode(string value) =>
        Base64UrlEncode(Encoding.UTF8.GetBytes(value));

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
