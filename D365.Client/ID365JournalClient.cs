namespace D365.Client;

using D365.Client.Models;

public interface ID365JournalClient
{
    Task<LedgerJournalHeaderResponse> CreateJournalHeaderAsync(LedgerJournalHeaderRequest request, CancellationToken ct = default);
    Task<LedgerJournalLineResponse> CreateJournalLineAsync(LedgerJournalLineRequest request, CancellationToken ct = default);
}
