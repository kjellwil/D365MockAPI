namespace D365.MockApi.Services;

using D365.MockApi.Models;

public interface IJournalStorageService
{
    void AddHeader(LedgerJournalHeaderResponse header);
    void AddLine(LedgerJournalLineResponse line);
    (IReadOnlyList<LedgerJournalHeaderResponse> Headers, IReadOnlyList<LedgerJournalLineResponse> Lines) GetAll();
    void Clear();
}
