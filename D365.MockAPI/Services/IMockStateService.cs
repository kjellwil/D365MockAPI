namespace D365.MockApi.Services;

using D365.MockApi.Models;

public interface IMockStateService
{
    bool ShouldFail();
    void SetFailAllCalls(bool value);
    void SetFailNextCall(bool value);
    void RecordCall(string endpoint, int statusCode);
    MockState GetState();
    IReadOnlyList<CallLogEntry> GetCallLog();
    void ResetAll();
}
