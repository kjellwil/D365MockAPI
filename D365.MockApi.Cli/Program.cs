using System.Text;
using D365.MockApi.Cli;
using D365.MockApi.Cli.Commands;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding  = Encoding.UTF8;

const string DefaultUrl = "http://localhost:5050";

// ── Argument parsing ─────────────────────────────────────────────────────────

var argList = args.ToList();

var urlIdx = argList.IndexOf("--url");
var baseUrl = DefaultUrl;
if (urlIdx >= 0 && urlIdx + 1 < argList.Count)
{
    baseUrl = argList[urlIdx + 1];
    argList.RemoveRange(urlIdx, 2);
}

var command = argList.Count > 0 ? argList[0].ToLower() : null;
var cmdArgs = argList.Count > 1 ? argList[1..].ToArray() : [];

// ── Help ──────────────────────────────────────────────────────────────────────

if (command is null or "-h" or "--help" or "help")
{
    PrintHelp(baseUrl);
    return 0;
}

// ── Dispatch ──────────────────────────────────────────────────────────────────

using var client = new MockApiClient(baseUrl);

try
{
    return command switch
    {
        "token"     => await new TokenCommand(client).RunAsync(),
        "header"    => await new JournalHeaderCommand(client).RunAsync(GetOption(cmdArgs, "--body"), GetOption(cmdArgs, "--token")),
        "line"      => await new JournalLineCommand(client).RunAsync(GetOption(cmdArgs, "--body"), GetOption(cmdArgs, "--token"), GetOption(cmdArgs, "--batch")),
        "flow"      => await new FlowCommand(client).RunAsync(GetOption(cmdArgs, "--header-body"), GetOption(cmdArgs, "--line-body")),
        "config"    => await new ConfigCommand(client).RunAsync(),
        "state"     => await new StateCommand(client).RunAsync(),
        "fail-all"    => await new AdminCommand(client).SetFailAllAsync(cmdArgs),
        "fail-next"   => await new AdminCommand(client).TriggerFailNextAsync(),
        "resetflags"  => await new AdminCommand(client).ResetFlagsAsync(),
        "reset"       => await new AdminCommand(client).ResetAllAsync(),
        _           => UnknownCommand(command)
    };
}
catch (FileNotFoundException ex)
{
    Output.Error(ex.Message);
    return 1;
}
catch (Exception ex)
{
    Output.Error($"Unexpected error: {ex.Message}");
    return 1;
}

// ── Helpers ───────────────────────────────────────────────────────────────────

static string? GetOption(string[] args, string name)
{
    var idx = Array.IndexOf(args, name);
    return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
}

static int UnknownCommand(string cmd)
{
    Output.Error($"Unknown command: '{cmd}'  (run without arguments to see help)");
    return 1;
}

static void PrintHelp(string url)
{
    Console.WriteLine();
    Console.WriteLine("  D365 Mock API — CLI");
    Console.WriteLine("  ───────────────────────────────────────────────────────────────");
    Console.WriteLine();
    Console.WriteLine("  USAGE");
    Console.WriteLine("    d365mock [--url <base-url>] <command> [options]");
    Console.WriteLine();
    Console.WriteLine($"  Default base URL: {url}");
    Console.WriteLine();
    Console.WriteLine("  COMMANDS — vanlige endepunkter");
    Console.WriteLine();
    Console.WriteLine("    token");
    Console.WriteLine("      Hent mock JWT-token fra /oauth2/v2.0/token");
    Console.WriteLine();
    Console.WriteLine("    header [--body <json|@file>] [--token <bearer>]");
    Console.WriteLine("      POST til /data/LedgerJournalHeaders");
    Console.WriteLine("      Bruker default-body hvis --body ikke er angitt");
    Console.WriteLine();
    Console.WriteLine("    line [--body <json|@file>] [--token <bearer>] [--batch <nr>]");
    Console.WriteLine("      POST til /data/LedgerJournalLines");
    Console.WriteLine("      --batch setter JournalBatchNumber i default-body");
    Console.WriteLine();
    Console.WriteLine("    flow [--header-body <json|@file>] [--line-body <json|@file>]");
    Console.WriteLine("      Kjører hele flyten: token → header → line");
    Console.WriteLine("      Batch-nummer fra header-responsen brukes automatisk i line-kallet");
    Console.WriteLine();
    Console.WriteLine("  COMMANDS — admin / feiltriggere");
    Console.WriteLine();
    Console.WriteLine("    config");
    Console.WriteLine("      Rask oversikt: feiltriggere, kall-teller og siste kall");
    Console.WriteLine();
    Console.WriteLine("    state");
    Console.WriteLine("      Vis gjeldende mock-tilstand og full kall-logg");
    Console.WriteLine();
    Console.WriteLine("    fail-all on|off");
    Console.WriteLine("      Slå FailAllCalls på eller av");
    Console.WriteLine();
    Console.WriteLine("    fail-next");
    Console.WriteLine("      Arm FailNextCall — neste kall returnerer HTTP 500");
    Console.WriteLine();
    Console.WriteLine("    resetFlags");
    Console.WriteLine("      Nullstill feiltriggere (FailAllCalls + FailNextCall → false). Beholder logg og tellere.");
    Console.WriteLine();
    Console.WriteLine("    reset");
    Console.WriteLine("      Full reset: feiltriggere, tellere og kall-logg slettes fra minnet.");
    Console.WriteLine();
    Console.WriteLine("  BODY-ARGUMENT");
    Console.WriteLine("    Inline JSON : --body '{\"JournalName\":\"GenJrn\"}'");
    Console.WriteLine("    Fra fil     : --body @min-header.json");
    Console.WriteLine();
    Console.WriteLine("  EKSEMPLER");
    Console.WriteLine("    d365mock flow");
    Console.WriteLine("    d365mock flow --url http://localhost:8080");
    Console.WriteLine("    d365mock header --body @test-data/header.json");
    Console.WriteLine("    d365mock line --batch 00003");
    Console.WriteLine("    d365mock fail-next && d365mock token");
    Console.WriteLine("    d365mock state");
    Console.WriteLine("    d365mock resetFlags");
    Console.WriteLine("    d365mock reset");
    Console.WriteLine();
}
