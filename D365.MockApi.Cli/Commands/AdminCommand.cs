namespace D365.MockApi.Cli.Commands;

public class AdminCommand(MockApiClient client)
{
    public async Task<int> SetFailAllAsync(string[] args)
    {
        var value = args.FirstOrDefault()?.ToLower();
        if (value is not "on" and not "off")
        {
            Output.Error("Usage: d365mock fail-all on|off");
            return 1;
        }

        var enable = value == "on";
        Output.Section($"fail-all → {value.ToUpper()}");
        Output.Request("POST", $"{client.BaseUrl}/api/mock-state",
            $$"""{"failAllCalls":{{enable.ToString().ToLower()}}}""");

        var result = await client.SetFailAllAsync(enable);
        Output.Response(result);

        if (result.IsSuccess)
            Output.Success($"FailAllCalls set to {(enable ? "ON" : "OFF")}");

        return result.IsSuccess ? 0 : 1;
    }

    public async Task<int> TriggerFailNextAsync()
    {
        Output.Section("fail-next");
        Output.Request("POST", $"{client.BaseUrl}/api/mock-state", """{"failNextCall":true}""");

        var result = await client.TriggerFailNextAsync();
        Output.Response(result);

        if (result.IsSuccess)
            Output.Success("FailNextCall armed — the next API call will return HTTP 500.");

        return result.IsSuccess ? 0 : 1;
    }

    public async Task<int> ResetFlagsAsync()
    {
        Output.Section("resetFlags");
        Output.Request("POST", $"{client.BaseUrl}/api/mock-state",
            """{"failAllCalls":false,"failNextCall":false}""");

        var result = await client.ResetFlagsAsync();
        Output.Response(result);

        if (result.IsSuccess)
            Output.Success("Feiltriggere nullstilt (FailAllCalls + FailNextCall → false).");

        return result.IsSuccess ? 0 : 1;
    }

    public async Task<int> ResetAllAsync()
    {
        Output.Section("reset — full reset");
        Output.Request("DELETE", $"{client.BaseUrl}/api/mock-state", null);

        var result = await client.ResetAllAsync();
        Output.Response(result);

        if (result.IsSuccess)
            Output.Success("Full reset utført: feiltriggere, tellere og kall-logg er nullstilt.");

        return result.IsSuccess ? 0 : 1;
    }
}
