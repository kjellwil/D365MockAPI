namespace D365.MockApi.Cli.Commands;

using System.Text.Json;

public class JournalHeaderCommand(MockApiClient client)
{
    public async Task<int> RunAsync(string? rawBody, string? bearerToken)
    {
        var body = rawBody is not null ? Defaults.ResolveBody(rawBody) : Defaults.JournalHeader();

        Output.Section("journal header");
        Output.Request("POST", $"{client.BaseUrl}/data/LedgerJournalHeaders", body);

        var result = await client.PostJournalHeaderAsync(body, bearerToken);
        Output.Response(result);

        if (result.IsSuccess)
        {
            TryPrintBatchNumber(result.Body);
            return 0;
        }
        return 1;
    }

    private static void TryPrintBatchNumber(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("JournalBatchNumber", out var bn))
                Output.Success($"JournalBatchNumber: {bn.GetString()}");
        }
        catch { /* ignore */ }
    }
}
