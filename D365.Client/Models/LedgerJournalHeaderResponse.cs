namespace D365.Client.Models;

using System.Text.Json.Serialization;

public class LedgerJournalHeaderResponse
{
    [JsonPropertyName("@odata.context")]
    public string ODataContext { get; init; } = string.Empty;

    [JsonPropertyName("@odata.etag")]
    public string ODataEtag { get; init; } = string.Empty;

    [JsonPropertyName("JournalBatchNumber")]
    public string JournalBatchNumber { get; init; } = string.Empty;

    [JsonPropertyName("JournalName")]
    public string JournalName { get; init; } = string.Empty;

    [JsonPropertyName("Description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("DataAreaId")]
    public string DataAreaId { get; init; } = string.Empty;

    [JsonPropertyName("JournalType")]
    public string JournalType { get; init; } = string.Empty;

    [JsonPropertyName("PostingLayer")]
    public string PostingLayer { get; init; } = "Current";

    [JsonPropertyName("Posted")]
    public bool Posted { get; init; }

    [JsonPropertyName("NumberOfLines")]
    public int NumberOfLines { get; init; }

    [JsonPropertyName("TotalDebit")]
    public decimal TotalDebit { get; init; }

    [JsonPropertyName("TotalCredit")]
    public decimal TotalCredit { get; init; }
}
