# D365 Mock API

Monorepo containing a mock server and CLI tool for Dynamics 365 Finance & Operations GL journal endpoints. Used for integration testing without real D365 credentials or network access.

## Projects

| Project | Description |
|---------|-------------|
| [`D365.MockApi/`](D365.MockApi/README.md) | ASP.NET Core 9 mock server — OData endpoints, failure simulation, real-time web UI |
| [`D365.MockApi.Cli/`](D365.MockApi.Cli/README.md) | CLI tool (`d365mock`) — test flows and control mock state from the terminal |

## Quick start

**Start the mock server:**
```bash
cd D365.MockApi
dotnet run
```

Server starts on `http://localhost:5050`.  
Web UI: `http://localhost:5050`  
Swagger: `http://localhost:5050/swagger`

**Use the CLI:**
```bash
cd D365.MockApi.Cli

# Run the full token → header → line flow
dotnet run -- flow

# Check mock state
dotnet run -- config

# Trigger a failure on the next call
dotnet run -- fail-next
dotnet run -- token   # → 500
dotnet run -- token   # → 200 (auto-reset)
```

## What it simulates

The mock covers the D365 FO GL journal integration flow:

1. **Token** — `POST /oauth2/v2.0/token` returns a mock JWT; accepts any client ID and secret
2. **Journal Header** — `POST /data/LedgerJournalHeaders` returns a generated `JournalBatchNumber`
3. **Journal Line** — `POST /data/LedgerJournalLines` accepts any body referencing the batch number

All requests are logged to daily NDJSON files in `D365.MockApi/mock-logs/`.

## Failure simulation

The mock supports two failure modes for testing error-handling code:

| Mode | How to activate | Effect |
|------|----------------|--------|
| Fail All Calls | Web UI toggle or `d365mock fail-all on` | Every business endpoint returns HTTP 500 |
| Fail Next Call | Web UI button or `d365mock fail-next` | Next business endpoint call returns HTTP 500, then auto-resets |

Admin endpoints (`/api/mock-state`) are always reachable even when `FailAllCalls` is on.

## Docker

```bash
cd D365.MockApi
docker build -t d365-mock-api .
docker run -p 8080:8080 -v "$(pwd)/mock-logs:/app/mock-logs" d365-mock-api
```

## Solution structure

```
D365.MockApi/
  Controllers/           Thin controllers — token, headers, lines, admin
  Services/              Business logic — mock state, journal service, logger
  Hubs/                  SignalR hub for real-time UI updates
  Models/                Request/response shapes
  wwwroot/               Single-page control UI
  Dockerfile

D365.MockApi.Cli/
  Commands/              One class per CLI command
  MockApiClient.cs       HTTP wrapper for all API calls
  Output.cs              Console formatting helpers
  Program.cs             Arg parsing and dispatch
```

## Pending — Iteration 2

Field names in response models are best-guess approximations. When real D365 credentials are available, update `Models/` and `Services/D365MockJournalService.cs` in the API project. See [D365.MockApi/README.md](D365.MockApi/README.md#iteration-2--real-d365-field-names) for the exact steps.
