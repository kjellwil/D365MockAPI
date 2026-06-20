namespace D365.MockApi.Services;

using System.Text;
using System.Text.Json;

public class NdjsonFileLogger : IMockRequestLogger
{
    private readonly string _logDirectory;
    private readonly ILogger<NdjsonFileLogger> _logger;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    private static readonly JsonSerializerOptions _serializerOptions = new() { WriteIndented = false };

    public NdjsonFileLogger(IConfiguration configuration, ILogger<NdjsonFileLogger> logger)
    {
        _logDirectory = configuration["MockSettings:LogDirectory"] ?? "./mock-logs";
        _logger = logger;
    }

    public async Task LogAsync(string endpoint, JsonElement body, bool hasAuthorizationHeader)
    {
        var entry = new
        {
            timestamp = DateTime.UtcNow.ToString("O"),
            endpoint,
            hasAuthorizationHeader,
            body
        };

        var line = JsonSerializer.Serialize(entry, _serializerOptions);

        await _writeLock.WaitAsync();
        try
        {
            Directory.CreateDirectory(_logDirectory);
            var filePath = Path.Combine(_logDirectory, $"requests-{DateTime.UtcNow:yyyy-MM-dd}.ndjson");
            await File.AppendAllTextAsync(filePath, line + Environment.NewLine, Encoding.UTF8);
            _logger.LogInformation("Logged {Endpoint} → {FilePath}", endpoint, filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write request log to file");
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
