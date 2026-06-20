namespace D365.MockApi.Services;

using D365.MockApi.Hubs;
using D365.MockApi.Models;
using Microsoft.AspNetCore.SignalR;

public class MockStateService : IMockStateService
{
    private readonly IHubContext<MockStateHub> _hubContext;
    private readonly object _lock = new();

    private bool _failAllCalls;
    private bool _failNextCall;
    private int _totalCalls;
    private DateTime? _lastCallAt;
    private int _totalFailedCalls;
    private DateTime? _lastFailedCallAt;
    private readonly List<CallLogEntry> _callLog = [];

    private const int MaxLogEntries = 100;

    public MockStateService(IHubContext<MockStateHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public bool ShouldFail()
    {
        lock (_lock)
        {
            if (_failAllCalls) return true;
            if (_failNextCall)
            {
                _failNextCall = false;
                _ = _hubContext.Clients.All.SendAsync("StateChanged", BuildState());
                return true;
            }
            return false;
        }
    }

    public void SetFailAllCalls(bool value)
    {
        lock (_lock)
        {
            _failAllCalls = value;
            _ = _hubContext.Clients.All.SendAsync("StateChanged", BuildState());
        }
    }

    public void SetFailNextCall(bool value)
    {
        lock (_lock)
        {
            _failNextCall = value;
            _ = _hubContext.Clients.All.SendAsync("StateChanged", BuildState());
        }
    }

    public void RecordCall(string endpoint, int statusCode)
    {
        var entry = new CallLogEntry
        {
            Timestamp = DateTime.UtcNow,
            Endpoint = endpoint,
            StatusCode = statusCode,
            IsError = statusCode >= 500
        };

        int totalCalls;
        int totalFailedCalls;
        DateTime lastCallAt;
        DateTime? lastFailedCallAt;

        lock (_lock)
        {
            _totalCalls++;
            _lastCallAt = entry.Timestamp;
            if (entry.IsError)
            {
                _totalFailedCalls++;
                _lastFailedCallAt = entry.Timestamp;
            }
            totalCalls       = _totalCalls;
            totalFailedCalls = _totalFailedCalls;
            lastCallAt       = entry.Timestamp;
            lastFailedCallAt = _lastFailedCallAt;
            _callLog.Insert(0, entry);
            if (_callLog.Count > MaxLogEntries)
                _callLog.RemoveAt(_callLog.Count - 1);
        }

        _ = _hubContext.Clients.All.SendAsync("CallLogged",
            new { entry, totalCalls, lastCallAt, totalFailedCalls, lastFailedCallAt });
    }

    public MockState GetState()
    {
        lock (_lock) return BuildState();
    }

    public IReadOnlyList<CallLogEntry> GetCallLog()
    {
        lock (_lock) return _callLog.AsReadOnly();
    }

    public void ResetAll()
    {
        lock (_lock)
        {
            _failAllCalls       = false;
            _failNextCall       = false;
            _totalCalls         = 0;
            _lastCallAt         = null;
            _totalFailedCalls   = 0;
            _lastFailedCallAt   = null;
            _callLog.Clear();
            _ = _hubContext.Clients.All.SendAsync("FullReset", BuildState());
        }
    }

    // Must be called inside _lock
    private MockState BuildState() => new()
    {
        FailAllCalls      = _failAllCalls,
        FailNextCall      = _failNextCall,
        TotalCalls        = _totalCalls,
        LastCallAt        = _lastCallAt,
        TotalFailedCalls  = _totalFailedCalls,
        LastFailedCallAt  = _lastFailedCallAt
    };
}
