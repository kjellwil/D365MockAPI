# CLAUDE.md — D365.MockApi

Project-specific instructions for Claude Code working in this directory.

## What this project is

ASP.NET Core 9 WebAPI that mocks the Dynamics 365 Finance & Operations GL journal OData endpoints. It is a test-support tool, not a production service. Field names in response models are approximations pending verification against a real D365 environment (see Iteration 2 in README.md).

## Architecture rules

**Thin controllers, fat services.** Controllers do nothing except parse the request, call one service method, and return the result. All business logic lives in `Services/`.

**Admin endpoints are never affected by failure simulation.** `MockStateController` must never call `_stateService.ShouldFail()`. The invariant is that `/api/mock-state` always responds, even when `FailAllCalls` is on — otherwise there is no escape hatch.

**Thread safety in `MockStateService`.** All reads and writes to shared state go inside `lock (_lock)`. SignalR broadcasts inside the lock must be fire-and-forget (`_ = SendAsync(...)`), not `await`, to avoid async-inside-lock deadlocks.

**PascalCase JSON everywhere.** `Program.cs` sets `PropertyNamingPolicy = null` to match D365's naming convention. Do not change this.

## Key files

| File | Role |
|------|------|
| `Services/MockStateService.cs` | Central state — `ShouldFail()`, `RecordCall()`, `ResetAll()` |
| `Services/D365MockJournalService.cs` | Generates mock OData responses; field names here need Iteration 2 update |
| `Models/LedgerJournalHeaderResponse.cs` | Response shape — field names marked `// TODO: Verify` |
| `Models/LedgerJournalLineResponse.cs` | Response shape — field names marked `// TODO: Verify` |
| `wwwroot/index.html` | Full control UI — SignalR client, no build step |
| `Program.cs` | DI wiring, middleware order, SignalR hub, Swagger |

## SignalR events

Three events are broadcast to all connected clients:

| Event | Payload | Triggered by |
|-------|---------|--------------|
| `StateChanged` | `MockState` | Any flag change |
| `CallLogged` | `{entry, totalCalls, lastCallAt, totalFailedCalls, lastFailedCallAt}` | Every `RecordCall()` |
| `FullReset` | `MockState` (zeroed) | `ResetAll()` |

The UI must handle all three. If you add new state, broadcast a `StateChanged` from inside the `lock`.

## Packages

- **Swashbuckle.AspNetCore 6.9.0** — do NOT upgrade to 7.x or 10.x; the `Microsoft.OpenApi.Models` namespace moved between major versions and would require rewriting all Swagger configuration.
- **Microsoft.ApplicationInsights.AspNetCore 3.1.2** — only activated when `ApplicationInsights:ConnectionString` is non-empty.

## Iteration 2 TODO

When real D365 credentials are available (expected Monday 2026-06-23):
1. `GET /data/LedgerJournalHeaders?$top=1` → update `Models/LedgerJournalHeaderResponse.cs`
2. `GET /data/LedgerJournalLines?$top=1` → update `Models/LedgerJournalLineResponse.cs`
3. Update `GetString(body, "FieldName")` calls in `Services/D365MockJournalService.cs`

Nothing else needs to change.

## Do not

- Add authentication middleware — the mock accepts any token
- Add input validation on journal request bodies — accept everything, log it
- Change the `lock` in `MockStateService` to use async-friendly primitives unless you fully understand the SignalR fire-and-forget pattern there
- Add `[Authorize]` attributes — integration tests run without a real token
