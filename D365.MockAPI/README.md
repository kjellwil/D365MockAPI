# D365 Mock API

ASP.NET Core 9 mock server that simulates the Dynamics 365 Finance & Operations GL journal OData endpoints. Used for integration testing without real D365 credentials or network access.

## What it does

- Accepts the same OAuth2 client-credentials token request that real D365 uses and returns a well-formed mock JWT
- Accepts `POST /data/LedgerJournalHeaders` and `POST /data/LedgerJournalLines` with any body and returns plausible OData responses
- Logs every request to daily NDJSON files
- Exposes a real-time web UI (SignalR) to watch traffic and trigger failure modes for testing error-handling code
- Ships as a Docker image with a mounted log volume

## Quick start

```bash
cd D365.MockApi
dotnet run
```

Default port: **5050** (configured in `Properties/launchSettings.json`).

Open `http://localhost:5050` for the control UI, or `http://localhost:5050/swagger` for the API explorer.

Override port:
```bash
dotnet run --urls "http://localhost:8080"
```

## Docker

```bash
# Build
docker build -t d365-mock-api .

# Run — mount log directory from host
docker run -p 8080:8080 -v "$(pwd)/mock-logs:/app/mock-logs" d365-mock-api
```

Override config via environment variables:
```bash
docker run -p 8080:8080 \
  -e MockSettings__LogDirectory=/app/mock-logs \
  -e ApplicationInsights__ConnectionString=InstrumentationKey=... \
  d365-mock-api
```

## Endpoints

### Authentication

```http
POST /oauth2/v2.0/token
POST /{tenantId}/oauth2/v2.0/token
Content-Type: application/x-www-form-urlencoded

grant_type=client_credentials&client_id=<any>&client_secret=<any>&scope=https://d365.dynamics.com/.default
```

Returns a mock JWT. Any `client_id`, `client_secret`, and `scope` are accepted — the mock never validates credentials.

### GL Journal Headers

```http
POST /data/LedgerJournalHeaders
Authorization: Bearer <token>
Content-Type: application/json

{
  "JournalName":  "GenJrn",
  "Description":  "Test journal",
  "DataAreaId":   "LYSE",
  "JournalType":  "Daily",
  "PostingLayer": "Current"
}
```

Returns a response with a generated `JournalBatchNumber` (sequential, zero-padded 5-digit number). Authorization header is optional — its presence is logged.

### GL Journal Lines

```http
POST /data/LedgerJournalLines
Authorization: Bearer <token>
Content-Type: application/json

{
  "JournalBatchNumber":           "00001",
  "AccountType":                  "Ledger",
  "LedgerDimensionAccount":       "110110",
  "TransDate":                    "2024-01-15",
  "Txt":                          "Test posting",
  "AmountCurDebit":               1000.00,
  "AmountCurCredit":              0,
  "CurrencyCode":                 "NOK",
  "OffsetAccountType":            "Ledger",
  "OffsetLedgerDimensionAccount": "200200",
  "Voucher":                      "TEST-001"
}
```

### Admin / mock state

| Method   | Path              | Description                                              |
|----------|-------------------|----------------------------------------------------------|
| `GET`    | `/api/mock-state` | Current state, call log (last 100), counters             |
| `POST`   | `/api/mock-state` | Set `failAllCalls` and/or `failNextCall`                 |
| `DELETE` | `/api/mock-state` | Full reset — clears flags, counters and call log         |

### Utility

| Method | Path      | Description            |
|--------|-----------|------------------------|
| `GET`  | `/health` | Returns `{"status":"healthy"}` |
| `GET`  | `/swagger` | Swagger UI (all environments) |

## Failure simulation

Two modes, controllable from the web UI or via `POST /api/mock-state`:

| Flag           | Effect                                                      |
|----------------|-------------------------------------------------------------|
| `FailAllCalls` | Every business endpoint returns HTTP 500 until turned off   |
| `FailNextCall` | The very next business endpoint call returns HTTP 500, then resets automatically |

Admin endpoints (`/api/mock-state`, `/health`) are architecturally exempt — they never call `ShouldFail()` and will always respond, even when `FailAllCalls` is on. This means you can always reset state from the UI or CLI.

```json
POST /api/mock-state
{ "failAllCalls": true }
{ "failNextCall": true }
{ "failAllCalls": false, "failNextCall": false }
```

## Web UI

Available at `http://localhost:5050/` (served from `wwwroot/index.html`).

- Toggle **Fail All Calls** on/off
- Arm **Fail Next Call** (resets automatically after one call)
- Live call log with timestamps, endpoints, and status codes
- Status counters — total calls, last call, total failed calls, last failure
- **Full Reset** button (with confirmation) — wipes all in-memory state
- All updates are pushed via SignalR — no polling, no refresh needed

## Request logging

Every call is appended to a daily NDJSON file (one JSON object per line):

```
mock-logs/requests-2024-01-15.ndjson
```

Example entry:
```json
{"timestamp":"2024-01-15T10:30:00Z","endpoint":"POST /data/LedgerJournalHeaders","hasAuthorizationHeader":true,"body":{"JournalName":"GenJrn","DataAreaId":"LYSE"}}
```

## Configuration

| Key                                   | Default           | Description                                    |
|---------------------------------------|-------------------|------------------------------------------------|
| `MockSettings:LogDirectory`           | `./mock-logs`     | Directory for NDJSON log files                 |
| `MockSettings:BaseUrl`                | `http://mock-d365`| Base URL used in `@odata.context` response fields |
| `ApplicationInsights:ConnectionString`| *(empty)*         | Application Insights — disabled when empty     |

Environment variable form: `MockSettings__LogDirectory`, `ApplicationInsights__ConnectionString`.

## Architecture

```
Controllers/          Thin — validate, delegate, return
  TokenController     POST /oauth2/v2.0/token
  LedgerJournalHeadersController
  LedgerJournalLinesController
  MockStateController  Admin: GET/POST/DELETE /api/mock-state

Services/
  MockTokenService     Generates mock JWT, calls ShouldFail()
  D365MockJournalService  Generates mock OData response, calls ShouldFail()
  MockStateService     Thread-safe in-memory state + SignalR broadcasts
  NdjsonFileLogger     Appends one JSON line per request to daily file

Hubs/
  MockStateHub         SignalR hub (receives connections, no server-side logic)

wwwroot/index.html     Single-page control UI
```

## Further reading

- [`docs/d365-integration.md`](docs/d365-integration.md) — real D365 FO interface reference: auth flow, environment URLs, OData field notes, Iteration 2 checklist

## Iteration 2 — real D365 field names

Field names in `Models/` are best-guess approximations marked `// TODO: Verify`. Once you have access to a real D365 environment, verify and update:

1. Fetch a real response: `GET /data/LedgerJournalHeaders?$top=1` and `GET /data/LedgerJournalLines?$top=1`
2. Update `Models/LedgerJournalHeaderResponse.cs` and `Models/LedgerJournalLineResponse.cs`
3. Update field mapping in `Services/D365MockJournalService.cs` (`GetString(body, "FieldName")`)
4. Update field names in the examples in this README

Only `Models/` and `Services/D365MockJournalService.cs` need changes — the rest of the stack is field-name-agnostic.
