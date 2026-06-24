
using System.Text.Json;
using D365.MockApi.Exceptions;
using D365.MockApi.Models;

namespace D365.MockApi.Services;

public class D365MockJournalService : IJournalService
{
    private int _headerCounter = 0;
    private int _lineCounter = 0;

    private readonly IMockRequestLogger _requestLogger;
    private readonly IMockStateService _stateService;
    private readonly IJournalStorageService _journalStorage;
    private readonly IConfiguration _configuration;

    public D365MockJournalService(
        IMockRequestLogger requestLogger,
        IMockStateService stateService,
        IJournalStorageService journalStorage,
        IConfiguration configuration)
    {
        _requestLogger = requestLogger;
        _stateService = stateService;
        _journalStorage = journalStorage;
        _configuration = configuration;
    }

    public async Task<LedgerJournalHeaderResponse> CreateHeaderAsync(JsonElement body, bool hasAuthorizationHeader)
    {
        await _requestLogger.LogAsync("POST /data/LedgerJournalHeaders", body, hasAuthorizationHeader);

        if (_stateService.ShouldFail()) {
            _stateService.RecordCall("POST /data/LedgerJournalHeaders", 500);
            throw new MockFailureException("Simulated failure (FailAllCalls or FailNextCall)");
        }

        var batchNumber = GenerateBatchNumber();
        var baseUrl = _configuration["MockSettings:BaseUrl"] ?? "http://mock-d365";

        var response = new LedgerJournalHeaderResponse {
            ODataContext = $"{baseUrl}/data/$metadata#LedgerJournalHeaders/$entity",
            ODataEtag = $"W/\"{GenerateEtag()}\"",
            JournalBatchNumber = batchNumber,
            JournalName = GetString(body, "JournalName"),
            Description = GetString(body, "Description"),
            DataAreaId = GetString(body, "DataAreaId"),
            JournalType = GetString(body, "JournalType"),
            PostingLayer = GetString(body, "PostingLayer", "Current"),
            Posted = false,
            NumberOfLines = 0,
            TotalDebit = 0m,
            TotalCredit = 0m
        };

        _journalStorage.AddHeader(response);
        _stateService.RecordCall("POST /data/LedgerJournalHeaders", 201);
        return response;
    }

    public async Task<LedgerJournalLineResponse> CreateLineAsync(JsonElement body, bool hasAuthorizationHeader)
    {
        await _requestLogger.LogAsync("POST /data/LedgerJournalLines", body, hasAuthorizationHeader);

        if (_stateService.ShouldFail()) {
            _stateService.RecordCall("POST /data/LedgerJournalLines", 500);
            throw new MockFailureException("Simulated failure (FailAllCalls or FailNextCall)");
        }

        var lineNumber = (decimal)Interlocked.Increment(ref _lineCounter);
        var baseUrl = _configuration["MockSettings:BaseUrl"] ?? "http://mock-d365";

        var response = new LedgerJournalLineResponse {
            ODataContext = $"{baseUrl}/data/$metadata#LedgerJournalLines/$entity",
            ODataEtag = $"W/\"{GenerateEtag()}\"",
            JournalBatchNumber = GetString(body, "JournalBatchNumber"),
            LineNumber = GetDecimal(body, "LineNumber", lineNumber),
            AccountType = GetString(body, "AccountType"),
            LedgerDimensionAccount = GetString(body, "LedgerDimensionAccount"),
            TransDate = GetString(body, "TransDate"),
            Txt = GetString(body, "Txt"),
            AmountCurDebit = GetDecimal(body, "AmountCurDebit"),
            AmountCurCredit = GetDecimal(body, "AmountCurCredit"),
            CurrencyCode = GetString(body, "CurrencyCode"),
            OffsetAccountType = GetString(body, "OffsetAccountType"),
            OffsetLedgerDimensionAccount = GetString(body, "OffsetLedgerDimensionAccount"),
            Voucher = GetString(body, "Voucher"),
            Company = GetString(body, "Company"),
            Posted = false
        };

        _journalStorage.AddLine(response);
        _stateService.RecordCall("POST /data/LedgerJournalLines", 201);
        return response;
    }

    private string GenerateBatchNumber()
    {
        var counter = Interlocked.Increment(ref _headerCounter);
        // TODO (Iteration 2): Verify exact format from real D365 — e.g. "00001" vs "JRNL-00001"
        return counter.ToString("D5");
    }

    private static string GenerateEtag() =>
        Convert.ToBase64String(Guid.NewGuid().ToByteArray());

    private static string GetString(JsonElement el, string property, string defaultValue = "")
    {
        if (el.ValueKind == JsonValueKind.Object) {
            return el.TryGetProperty(property, out var val) && val.ValueKind == JsonValueKind.String
                ? val.GetString() ?? defaultValue
                : defaultValue;
        }
        else if (el.ValueKind == JsonValueKind.Array) {
            return el[0].TryGetProperty(property, out var val) && val.ValueKind == JsonValueKind.String
                ? val.GetString() ?? defaultValue
                : defaultValue;
        }
        else return defaultValue;
    }

    private static decimal GetDecimal(JsonElement el, string property, decimal defaultValue = 0m)
    {
        if (el.ValueKind == JsonValueKind.Object) {

            if (el.TryGetProperty(property, out var val) &&
                val.ValueKind == JsonValueKind.Number &&
                val.TryGetDecimal(out var d))
                return d;
        }
        else if (el.ValueKind == JsonValueKind.Array) {

            if (el[0].TryGetProperty(property, out var val) &&
                val.ValueKind == JsonValueKind.Number &&
                val.TryGetDecimal(out var d))
                return d;
        }
        else return defaultValue;

        return defaultValue;
    }
}
