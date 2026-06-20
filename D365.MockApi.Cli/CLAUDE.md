# CLAUDE.md — D365.MockApi.Cli

Project-specific instructions for Claude Code working in this directory.

## What this project is

Console CLI (`d365mock`) that wraps the D365 Mock API REST endpoints. It is a developer convenience tool — not a library, not a service. Its sole job is to format commands and display responses readably.

## Architecture rules

**One command = one class.** Each command lives in `Commands/<Name>Command.cs` and has a single public `RunAsync()` method (with whatever args it needs). `Program.cs` only does argument parsing and dispatch — no business logic there.

**`MockApiClient` owns all HTTP.** If a new endpoint is added to the API, add a corresponding method to `MockApiClient.cs` first, then call it from the command. Commands never construct `HttpClient` or `HttpRequestMessage` directly.

**`Output` owns all console formatting.** Commands call `Output.Section()`, `Output.Request()`, `Output.Response()`, `Output.Success()`, `Output.Error()`, etc. Commands never write to `Console` directly except through `Output`. If a new display pattern is needed, add a helper to `Output.cs`.

**Admin commands are always safe.** All commands that target `/api/mock-state` (config, state, resetFlags, reset, fail-all, fail-next) must work regardless of `FailAllCalls` state. Do not route them through any fail-check logic.

## Key files

| File | Role |
|------|------|
| `Program.cs` | Arg parsing, URL extraction, command dispatch, help text |
| `MockApiClient.cs` | All HTTP calls — returns `ApiResponse` record |
| `Output.cs` | Console formatting — colours, tables, JSON pretty-print |
| `Defaults.cs` | Default request bodies for header and line commands |
| `Commands/FlowCommand.cs` | Orchestrates token → header → line, extracts batch number |
| `Commands/AdminCommand.cs` | All four admin operations |

## Adding a new command

1. Create `Commands/MyCommand.cs` with `public class MyCommand(MockApiClient client)` and `public async Task<int> RunAsync(...)`.
2. Add the HTTP method to `MockApiClient.cs`.
3. Add a dispatch case in `Program.cs` switch expression.
4. Add a help text block in `PrintHelp()` in `Program.cs`.

## Console encoding

`Console.OutputEncoding = Encoding.UTF8` is set at the top of `Program.cs`. This is required for ✓ and ✗ to render correctly in Windows Terminal. Do not remove it.

## Return codes

Commands return `0` on success, `1` on failure (network error or non-2xx response). This is important — callers can chain commands with `&&` in a shell script.

## Do not

- Add interactive prompts — the tool is designed for scripting and pipeline use
- Add retry logic — that is the caller's responsibility
- Add `--json` or `--quiet` flags unless the user asks — keep output human-readable by default
- Change the arg parsing to a framework (Spectre.Console, System.CommandLine, etc.) without discussing it first — the current manual parsing is intentional simplicity
