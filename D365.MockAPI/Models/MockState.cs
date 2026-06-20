namespace D365.MockApi.Models;

public class MockState
{
    public bool FailAllCalls { get; init; }
    public bool FailNextCall { get; init; }
    public int TotalCalls { get; init; }
    public DateTime? LastCallAt { get; init; }
    public int TotalFailedCalls { get; init; }
    public DateTime? LastFailedCallAt { get; init; }
}

public class CallLogEntry
{
    public DateTime Timestamp { get; init; }
    public string Endpoint { get; init; } = string.Empty;
    public int StatusCode { get; init; }
    public bool IsError { get; init; }
}
