namespace D365.MockApi.Cli;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;

public record ApiResponse(int Status, string Body, long ElapsedMs, string Method, string Url)
{
    public bool IsSuccess => Status is >= 200 and < 300;
}

public class MockApiClient : IDisposable
{
    private readonly HttpClient _http;
    public string BaseUrl { get; }

    public MockApiClient(string baseUrl)
    {
        BaseUrl = baseUrl.TrimEnd('/');
        _http = new HttpClient { BaseAddress = new Uri(BaseUrl + "/") };
    }

    public async Task<ApiResponse> GetTokenAsync(string clientId = "test-client", string clientSecret = "test-secret")
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"]    = "client_credentials",
            ["client_id"]     = clientId,
            ["client_secret"] = clientSecret,
            ["scope"]         = "https://d365.dynamics.com/.default"
        });
        return await SendAsync(HttpMethod.Post, "oauth2/v2.0/token", form);
    }

    public async Task<ApiResponse> PostJournalHeaderAsync(string json, string? bearerToken = null) =>
        await SendJsonAsync("data/LedgerJournalHeaders", json, bearerToken);

    public async Task<ApiResponse> PostJournalLineAsync(string json, string? bearerToken = null) =>
        await SendJsonAsync("data/LedgerJournalLines", json, bearerToken);

    public async Task<ApiResponse> GetStateAsync() =>
        await SendAsync(HttpMethod.Get, "api/mock-state", null);

    public async Task<ApiResponse> SetFailAllAsync(bool value) =>
        await SendJsonAsync("api/mock-state", $$"""{"failAllCalls":{{value.ToString().ToLower()}}}""", null);

    public async Task<ApiResponse> TriggerFailNextAsync() =>
        await SendJsonAsync("api/mock-state", """{"failNextCall":true}""", null);

    public async Task<ApiResponse> ResetFlagsAsync() =>
        await SendJsonAsync("api/mock-state", """{"failAllCalls":false,"failNextCall":false}""", null);

    public async Task<ApiResponse> ResetAllAsync() =>
        await SendAsync(HttpMethod.Delete, "api/mock-state", null);

    private async Task<ApiResponse> SendJsonAsync(string path, string json, string? bearerToken)
    {
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
        if (bearerToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        return await SendRequestAsync(request);
    }

    private async Task<ApiResponse> SendAsync(HttpMethod method, string path, HttpContent? content)
    {
        var request = new HttpRequestMessage(method, path) { Content = content };
        return await SendRequestAsync(request);
    }

    private async Task<ApiResponse> SendRequestAsync(HttpRequestMessage request)
    {
        var url = new Uri(_http.BaseAddress!, request.RequestUri!).ToString();
        var sw = Stopwatch.StartNew();
        try
        {
            var response = await _http.SendAsync(request);
            sw.Stop();
            var body = await response.Content.ReadAsStringAsync();
            return new ApiResponse((int)response.StatusCode, body, sw.ElapsedMilliseconds,
                request.Method.Method, url);
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            return new ApiResponse(0, $"Connection failed: {ex.Message}", sw.ElapsedMilliseconds,
                request.Method.Method, url);
        }
    }

    public void Dispose() => _http.Dispose();
}
