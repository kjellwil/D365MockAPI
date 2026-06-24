namespace D365.MockApi.Services;

using D365.MockApi.Hubs;
using D365.MockApi.Models;
using Microsoft.AspNetCore.SignalR;

public class JournalStorageService : IJournalStorageService
{
    private readonly IHubContext<MockStateHub> _hubContext;
    private readonly object _lock = new();
    private readonly List<LedgerJournalHeaderResponse> _headers = [];
    private readonly List<LedgerJournalLineResponse> _lines = [];

    public JournalStorageService(IHubContext<MockStateHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public void AddHeader(LedgerJournalHeaderResponse header)
    {
        lock (_lock) _headers.Add(header);
        _ = _hubContext.Clients.All.SendAsync("JournalHeaderCreated", header);
    }

    public void AddLine(LedgerJournalLineResponse line)
    {
        lock (_lock) _lines.Add(line);
        _ = _hubContext.Clients.All.SendAsync("JournalLineCreated", line);
    }

    public (IReadOnlyList<LedgerJournalHeaderResponse> Headers, IReadOnlyList<LedgerJournalLineResponse> Lines) GetAll()
    {
        lock (_lock) return (_headers.AsReadOnly(), _lines.AsReadOnly());
    }

    public void Clear()
    {
        lock (_lock)
        {
            _headers.Clear();
            _lines.Clear();
        }
    }
}
