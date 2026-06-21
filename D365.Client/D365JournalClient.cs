namespace D365.Client;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using D365.Client.Models;
using Microsoft.Extensions.Options;

public class D365JournalClient : ID365JournalClient
{
    private readonly HttpClient _http;
    private readonly HttpClient _authHttp;
    private readonly D365ClientOptions _options;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private string? _accessToken;
    private DateTimeOffset _tokenExpiresAt = DateTimeOffset.MinValue;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null
    };

    public D365JournalClient(HttpClient http, IHttpClientFactory httpClientFactory, IOptions<D365ClientOptions> options)
    {
        _http = http;
        _authHttp = httpClientFactory.CreateClient("D365Auth");
        _options = options.Value;
        _http.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/') + "/");
    }

    public async Task<LedgerJournalHeaderResponse> CreateJournalHeaderAsync(LedgerJournalHeaderRequest request, CancellationToken ct = default)
    {
        await EnsureTokenAsync(ct);
        var response = await _http.PostAsJsonAsync("data/LedgerJournalHeaders", request, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LedgerJournalHeaderResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from D365 LedgerJournalHeaders.");
    }

    public async Task<LedgerJournalLineResponse> CreateJournalLineAsync(LedgerJournalLineRequest request, CancellationToken ct = default)
    {
        await EnsureTokenAsync(ct);
        var response = await _http.PostAsJsonAsync("data/LedgerJournalLines", request, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LedgerJournalLineResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from D365 LedgerJournalLines.");
    }

    private async Task EnsureTokenAsync(CancellationToken ct)
    {
        var buffer = TimeSpan.FromSeconds(_options.TokenRefreshBufferSeconds);
        if (_accessToken is not null && DateTimeOffset.UtcNow < _tokenExpiresAt - buffer)
            return;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (_accessToken is not null && DateTimeOffset.UtcNow < _tokenExpiresAt - buffer)
                return;

            var token = await AcquireTokenAsync(ct);
            _accessToken = token.AccessToken;
            _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(token.ExpiresIn);
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    private async Task<TokenResponse> AcquireTokenAsync(CancellationToken ct)
    {
        var tokenUrl = $"https://login.microsoftonline.com/{_options.TenantId}/oauth2/v2.0/token";
        var scope = $"{_options.BaseUrl.TrimEnd('/')}/.default";

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"]    = "client_credentials",
            ["client_id"]     = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["scope"]         = scope
        });

        var response = await _authHttp.PostAsync(tokenUrl, form, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: ct)
               ?? throw new InvalidOperationException("Empty token response from Azure AD.");
    }
}
