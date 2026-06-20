namespace D365.MockApi.Cli.Commands;

using System.Text.Json;

public class StateCommand(MockApiClient client)
{
    public async Task<int> RunAsync()
    {
        Output.Section("mock state");
        Output.Request("GET", $"{client.BaseUrl}/api/mock-state");

        var result = await client.GetStateAsync();
        Output.Response(result);

        if (!result.IsSuccess) return 1;

        try
        {
            using var doc = JsonDocument.Parse(result.Body);
            var root = doc.RootElement;
            var state = root.TryGetProperty("state",   out var s) ? s : root;
            var log   = root.TryGetProperty("callLog", out var l)
                ? l.EnumerateArray().ToArray()
                : [];

            Output.StateTable(state, log);
        }
        catch (JsonException)
        {
            Output.Error("Could not parse state response.");
            return 1;
        }

        return 0;
    }
}
