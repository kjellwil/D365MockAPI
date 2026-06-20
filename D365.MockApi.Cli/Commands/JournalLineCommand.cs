namespace D365.MockApi.Cli.Commands;

public class JournalLineCommand(MockApiClient client)
{
    public async Task<int> RunAsync(string? rawBody, string? bearerToken, string? batchNumber)
    {
        var body = rawBody is not null
            ? Defaults.ResolveBody(rawBody)
            : Defaults.JournalLine(batchNumber);

        Output.Section("journal line");
        Output.Request("POST", $"{client.BaseUrl}/data/LedgerJournalLines", body);

        var result = await client.PostJournalLineAsync(body, bearerToken);
        Output.Response(result);

        return result.IsSuccess ? 0 : 1;
    }
}
