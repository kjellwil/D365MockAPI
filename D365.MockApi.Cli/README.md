# D365 Mock API — CLI

Command-line tool for interacting with the [D365 Mock API](../D365.MockApi/README.md). Lets you test the full token → header → line flow from a terminal, trigger failure modes, and inspect mock state — without needing curl, Postman, or a browser.

## Installation / running

```bash
# Run directly from source
cd D365.MockApi.Cli
dotnet run -- <command> [options]

# Or publish as a self-contained executable
dotnet publish -c Release -r win-x64 --self-contained
```

Default target: `http://localhost:5050`. Override with `--url`:

```bash
dotnet run -- --url http://localhost:8080 token
```

## Commands

### Business endpoints

```bash
# Get a mock JWT token
d365mock token

# Create a journal header (uses built-in default body)
d365mock header

# Create a journal header from a file
d365mock header --body @test-data/header.json

# Create a journal line
d365mock line

# Create a journal line with a specific batch number
d365mock line --batch 00003

# Full flow: token → header → line (batch number passed automatically)
d365mock flow
d365mock flow --header-body @header.json --line-body @line.json
```

### Admin

```bash
# Quick status: fail flags + call counters
d365mock config

# Full state: flags + counters + last 20 call log entries
d365mock state

# Turn FailAllCalls on (every endpoint returns 500)
d365mock fail-all on

# Turn FailAllCalls off
d365mock fail-all off

# Arm FailNextCall (next business call returns 500, then auto-resets)
d365mock fail-next

# Reset fail flags only (keeps call log and counters)
d365mock resetFlags

# Full reset: flags + counters + call log wiped from memory
d365mock reset
```

## Body argument

The `--body` argument accepts either inline JSON or a file path prefixed with `@`:

```bash
d365mock header --body '{"JournalName":"GenJrn","DataAreaId":"LYSE"}'
d365mock header --body @test-data/header.json
```

## Output

Every command prints the HTTP method, URL, and request body (truncated), then the status code and elapsed milliseconds, then the formatted response body. Status codes are coloured green (2xx) or red (5xx).

```
── token

  ► POST http://localhost:5050/oauth2/v2.0/token
  ◄ 200  (42ms)

    {
      "token_type": "Bearer",
      "expires_in": 3600,
      ...
    }

  ✓ Token received (expires in 3600s)
```

## Failure simulation workflow

```bash
# Test that your code handles 500 on the token endpoint
d365mock fail-next
d365mock token          # → 500
d365mock token          # → 200 (flag auto-reset)

# Test your code handles sustained failures
d365mock fail-all on
d365mock flow           # → 500 on token
d365mock resetFlags     # Admin call — always works even with FailAll on
d365mock flow           # → 200 again
```

## Project structure

```
Program.cs            Entry point — arg parsing, dispatch, help text
MockApiClient.cs      HTTP client wrapper (all API calls)
Output.cs             Console formatting helpers (colours, tables, JSON)
Defaults.cs           Default request bodies (header, line)
Commands/
  TokenCommand.cs
  JournalHeaderCommand.cs
  JournalLineCommand.cs
  FlowCommand.cs        Orchestrates the full token → header → line flow
  StateCommand.cs       Shows full state + call log table
  ConfigCommand.cs      Shows compact flags + counters
  AdminCommand.cs       SetFailAll, TriggerFailNext, ResetFlags, ResetAll
```

## Notes

- The CLI uses `Console.OutputEncoding = UTF8` so that ✓ and ✗ render correctly in Windows Terminal. If symbols are missing, ensure your terminal font supports Unicode.
- All admin commands (`config`, `state`, `resetFlags`, `reset`, `fail-all`, `fail-next`) call `/api/mock-state` directly and are immune to `FailAllCalls` — you can always recover from a stuck fail state.
