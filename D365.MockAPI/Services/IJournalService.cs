namespace D365.MockApi.Services;

using System.Text.Json;
using D365.MockApi.Models;

public interface IJournalService
{
    Task<LedgerJournalHeaderResponse> CreateHeaderAsync(JsonElement body, bool hasAuthorizationHeader);
    Task<LedgerJournalLineResponse> CreateLineAsync(JsonElement body, bool hasAuthorizationHeader);
}
