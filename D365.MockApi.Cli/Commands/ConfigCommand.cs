namespace D365.MockApi.Cli.Commands;

using System.Text.Json;

public class ConfigCommand(MockApiClient client)
{
    public async Task<int> RunAsync()
    {
        Output.Section("config / statistikk");

        var result = await client.GetStateAsync();

        if (!result.IsSuccess)
        {
            Output.Error($"Kan ikke nå mock API på {client.BaseUrl}");
            Output.Info("Er serveren startet?  Prøv:  d365mock state");
            return 1;
        }

        try
        {
            using var doc = JsonDocument.Parse(result.Body);
            var root  = doc.RootElement;
            var state = root.TryGetProperty("state", out var s) ? s : root;

            var failAll  = Prop(state, "FailAllCalls", "failAllCalls")  is { } fa && fa.GetBoolean();
            var failNext = Prop(state, "FailNextCall", "failNextCall")  is { } fn && fn.GetBoolean();
            var totalEl  = Prop(state, "TotalCalls",   "totalCalls");
            var total    = totalEl.HasValue ? totalEl.Value.GetInt32() : 0;
            var lastEl   = Prop(state, "LastCallAt",   "lastCallAt");
            var lastStr  = lastEl.HasValue ? lastEl.Value.GetString() : null;
            var last     = lastStr is not null && DateTimeOffset.TryParse(lastStr, out var dt)
                ? dt.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss")
                : "—";

            Console.WriteLine();

            // Feiltriggere
            Write("  Feiltriggere", ConsoleColor.DarkGray);
            Console.WriteLine();
            Row("    Fail All Calls :",
                failAll  ? "ON  ← alle kall returnerer 500!" : "off",
                failAll  ? ConsoleColor.Red   : ConsoleColor.Green);
            Row("    Fail Next Call :",
                failNext ? "ARMED  ← neste kall returnerer 500" : "off",
                failNext ? ConsoleColor.Yellow : ConsoleColor.DarkGray);

            Console.WriteLine();

            // Statistikk
            Write("  Statistikk", ConsoleColor.DarkGray);
            Console.WriteLine();
            Row("    Totalt antall kall :", total.ToString(), ConsoleColor.White);
            Row("    Siste kall         :", last, ConsoleColor.White);
            Row("    Mock API base URL  :", client.BaseUrl, ConsoleColor.DarkCyan);

            Console.WriteLine();

            if (failAll)
            {
                Output.Warn("FailAllCalls er PÅ — kjør  d365mock resetFlags  for å nullstille");
            }
            else if (failNext)
            {
                Output.Warn("FailNextCall er armet — neste business-kall vil feile");
            }
            else
            {
                Output.Success("Ingen feiltriggere aktive");
            }
        }
        catch (JsonException)
        {
            Output.Error("Kunne ikke parse state-respons.");
            return 1;
        }

        Output.Info("For full kall-logg: d365mock state");
        Console.WriteLine();
        return 0;
    }

    private static JsonElement? Prop(JsonElement el, string pascal, string camel)
    {
        if (el.TryGetProperty(pascal, out var v1)) return v1;
        if (el.TryGetProperty(camel,  out var v2)) return v2;
        return null;
    }

    private static void Row(string label, string value, ConsoleColor valueColor)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(label);
        Console.Write("  ");
        Console.ForegroundColor = valueColor;
        Console.WriteLine(value);
        Console.ResetColor();
    }

    private static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }
}
