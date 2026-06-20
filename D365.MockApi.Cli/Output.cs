namespace D365.MockApi.Cli;

using System.Text.Json;

public static class Output
{
    private static readonly JsonSerializerOptions _pretty = new() { WriteIndented = true };

    public static void Request(string method, string url, string? body = null)
    {
        Write("  ► ", ConsoleColor.Cyan);
        Write($"{method} ", ConsoleColor.White);
        WriteLine(url, ConsoleColor.DarkCyan);
        if (body is not null)
        {
            WriteLine("    " + Truncate(body, 120), ConsoleColor.DarkGray);
        }
    }

    public static void Response(ApiResponse result)
    {
        var isOk = result.IsSuccess;
        var statusColor = result.Status == 0 ? ConsoleColor.Red
            : isOk ? ConsoleColor.Green : ConsoleColor.Red;

        Write("  ◄ ", ConsoleColor.Cyan);
        var statusText = result.Status == 0 ? "NO RESPONSE" : $"{result.Status}";
        Write(statusText, statusColor);
        WriteLine($"  ({result.ElapsedMs}ms)", ConsoleColor.DarkGray);
        Console.WriteLine();

        if (!string.IsNullOrWhiteSpace(result.Body))
            PrintJson(result.Body);

        Console.WriteLine();
    }

    public static void Section(string title)
    {
        Console.WriteLine();
        Write("── ", ConsoleColor.DarkGray);
        WriteLine(title, ConsoleColor.Yellow);
    }

    public static void Success(string msg) => WriteLine($"  ✓ {msg}", ConsoleColor.Green);
    public static void Warn(string msg)    => WriteLine($"  ⚠ {msg}", ConsoleColor.Yellow);
    public static void Error(string msg)   => WriteLine($"  ✗ {msg}", ConsoleColor.Red);
    public static void Info(string msg)    => WriteLine($"  {msg}", ConsoleColor.Gray);

    public static void StateTable(JsonElement state, JsonElement[] log)
    {
        // API returns PascalCase (matches D365 convention set in Program.cs of the mock)
        var failAll  = Prop(state, "FailAllCalls",  "failAllCalls")  is { } fa && fa.GetBoolean();
        var failNext = Prop(state, "FailNextCall",  "failNextCall")  is { } fn && fn.GetBoolean();
        var totalEl  = Prop(state, "TotalCalls",    "totalCalls");
        var total    = totalEl.HasValue ? totalEl.Value.GetInt32() : 0;
        var lastEl   = Prop(state, "LastCallAt",    "lastCallAt");
        var lastCall = lastEl.HasValue ? lastEl.Value.GetString() : null;

        Console.WriteLine();
        Row("  Fail All Calls :", failAll  ? "ON"  : "OFF",  failAll  ? ConsoleColor.Red : ConsoleColor.Green);
        Row("  Fail Next Call :", failNext ? "ARMED" : "off", failNext ? ConsoleColor.Yellow : ConsoleColor.DarkGray);
        Row("  Total Calls    :", total.ToString(), ConsoleColor.White);
        Row("  Last Call      :", lastCall is not null ? FormatDate(lastCall) : "—", ConsoleColor.White);

        if (log.Length == 0) return;

        Console.WriteLine();
        WriteHeader();
        foreach (var entry in log.Take(20))
        {
            var ts   = Prop(entry, "Timestamp",  "timestamp")  is { } t ? FormatDate(t.GetString()!) : "?";
            var ep   = Prop(entry, "Endpoint",   "endpoint")   is { } e ? e.GetString()! : "?";
            var sc   = Prop(entry, "StatusCode", "statusCode") is { } s ? s.GetInt32() : 0;
            var err  = sc >= 500;

            Write($"  {ts,-22}", ConsoleColor.DarkGray);
            Write($"  {ep,-42}", ConsoleColor.Gray);
            var statusStr = err ? $"{sc} ✗" : $"{sc} ✓";
            WriteLine($"  {statusStr}", err ? ConsoleColor.Red : ConsoleColor.Green);
        }
        Console.WriteLine();
    }

    public static void Help(string text) => Console.WriteLine(text);

    private static void PrintJson(string raw)
    {
        try
        {
            var doc  = JsonDocument.Parse(raw);
            var pretty = JsonSerializer.Serialize(doc, _pretty);
            foreach (var line in pretty.Split('\n'))
                WriteLine("    " + line, ConsoleColor.DarkGray);
        }
        catch
        {
            WriteLine("    " + raw, ConsoleColor.DarkGray);
        }
    }

    private static void WriteHeader()
    {
        Write($"  {"DATO/TID",-22}", ConsoleColor.DarkGray);
        Write($"  {"ENDEPUNKT",-42}", ConsoleColor.DarkGray);
        WriteLine($"  STATUS", ConsoleColor.DarkGray);
        WriteLine("  " + new string('─', 72), ConsoleColor.DarkGray);
    }

    private static void Row(string label, string value, ConsoleColor valueColor)
    {
        Write(label, ConsoleColor.DarkGray);
        Write("  ");
        WriteLine(value, valueColor);
    }

    private static JsonElement? Prop(JsonElement el, string pascal, string camel)
    {
        if (el.TryGetProperty(pascal, out var v1)) return v1;
        if (el.TryGetProperty(camel,  out var v2)) return v2;
        return null;
    }

    private static string FormatDate(string iso)
    {
        if (DateTimeOffset.TryParse(iso, out var dt))
            return dt.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
        return iso;
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s[..max] + "…";

    private static void Write(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    private static void WriteLine(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
