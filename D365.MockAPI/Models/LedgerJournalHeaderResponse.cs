namespace D365.MockApi.Models;

using System.Text.Json.Serialization;

// TODO (Iteration 2): Verify ALL field names against real D365 environment.
// Run: GET /data/LedgerJournalHeaders?$top=1 against a live instance and reconcile.
public class LedgerJournalHeaderResponse
{
    [JsonPropertyName("@odata.context")]
    public string ODataContext { get; init; } = string.Empty;

    [JsonPropertyName("@odata.etag")]
    public string ODataEtag { get; init; } = string.Empty;

    // TODO: Verify field name — might be "JournalNum" in some D365 versions
    [JsonPropertyName("JournalBatchNumber")]
    public string JournalBatchNumber { get; init; } = string.Empty;

    // TODO: Verify — might be "JournalNameId"
    [JsonPropertyName("JournalName")]
    public string JournalName { get; init; } = string.Empty;

    [JsonPropertyName("Description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("DataAreaId")]
    public string DataAreaId { get; init; } = string.Empty;

    // TODO: Verify enum values — "Daily", "Periodic", "Revenue", "Approval"
    [JsonPropertyName("JournalType")]
    public string JournalType { get; init; } = string.Empty;

    // TODO: Verify enum values — "Current", "Tax", "Operations", "CustomLayer1"..
    [JsonPropertyName("PostingLayer")]
    public string PostingLayer { get; init; } = "Current";

    [JsonPropertyName("Posted")]
    public bool Posted { get; init; } = false;

    [JsonPropertyName("NumberOfLines")]
    public int NumberOfLines { get; init; } = 0;

    // TODO: Verify decimal precision — D365 typically uses 2 decimal places for currency
    [JsonPropertyName("TotalDebit")]
    public decimal TotalDebit { get; init; } = 0m;

    [JsonPropertyName("TotalCredit")]
    public decimal TotalCredit { get; init; } = 0m;
}
