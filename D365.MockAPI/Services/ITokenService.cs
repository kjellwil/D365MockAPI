namespace D365.MockApi.Services;

using D365.MockApi.Models;

public interface ITokenService
{
    TokenResponse GenerateToken(string? clientId, string? scope);
}
