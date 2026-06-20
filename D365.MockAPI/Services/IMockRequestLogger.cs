namespace D365.MockApi.Services;

using System.Text.Json;

public interface IMockRequestLogger
{
    Task LogAsync(string endpoint, JsonElement body, bool hasAuthorizationHeader);
}
