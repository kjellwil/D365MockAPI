namespace D365.MockApi.Cli.Commands;

using System.Text.Json;

public class FlowCommand(MockApiClient client)
{
    public async Task<int> RunAsync(string? headerBody, string? lineBody)
    {
        // 1 — Token
        Output.Section("step 1/3 — token");
        Output.Request("POST", $"{client.BaseUrl}/oauth2/v2.0/token",
            "grant_type=client_credentials&client_id=test-client&client_secret=test-secret");

        var tokenResult = await client.GetTokenAsync();
        Output.Response(tokenResult);

        if (!tokenResult.IsSuccess)
        {
            Output.Error("Token request failed — aborting flow.");
            return 1;
        }

        var token = ExtractToken(tokenResult.Body);

        // 2 — Journal header
        var resolvedHeader = headerBody is not null
            ? Defaults.ResolveBody(headerBody)
            : Defaults.JournalHeader();

        Output.Section("step 2/3 — journal header");
        Output.Request("POST", $"{client.BaseUrl}/data/LedgerJournalHeaders", resolvedHeader);

        var headerResult = await client.PostJournalHeaderAsync(resolvedHeader, token);
        Output.Response(headerResult);

        if (!headerResult.IsSuccess)
        {
            Output.Error("Journal header failed — aborting flow.");
            return 1;
        }

        var batchNumber = ExtractBatchNumber(headerResult.Body);
        if (batchNumber is not null)
            Output.Success($"JournalBatchNumber: {batchNumber}");

        // 3 — Journal line
        var resolvedLine = lineBody is not null
            ? Defaults.ResolveBody(lineBody)
            : Defaults.JournalLine(batchNumber);

        Output.Section("step 3/3 — journal line");
        Output.Request("POST", $"{client.BaseUrl}/data/LedgerJournalLines", resolvedLine);

        var lineResult = await client.PostJournalLineAsync(resolvedLine, token);
        Output.Response(lineResult);

        if (lineResult.IsSuccess)
        {
            Output.Section("flow complete");
            Output.Success("All three calls succeeded.");
            return 0;
        }

        Output.Error("Journal line failed.");
        return 1;
    }

    private static string? ExtractToken(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("access_token", out var t) ? t.GetString() : null;
        }
        catch { return null; }
    }

    private static string? ExtractBatchNumber(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("JournalBatchNumber", out var bn) ? bn.GetString() : null;
        }
        catch { return null; }
    }
}
