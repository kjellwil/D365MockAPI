namespace D365.MockApi.Cli.Commands;

public class TokenCommand(MockApiClient client)
{
    public async Task<int> RunAsync()
    {
        Output.Section("token");
        Output.Request("POST", $"{client.BaseUrl}/oauth2/v2.0/token",
            "grant_type=client_credentials&client_id=test-client&client_secret=test-secret");

        var result = await client.GetTokenAsync();
        Output.Response(result);

        return result.IsSuccess ? 0 : 1;
    }
}
