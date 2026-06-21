namespace D365.Client.Models;

using System.Text.Json.Serialization;

public class LedgerJournalHeaderRequest
{
    [JsonPropertyName("JournalName")]
    public string JournalName { get; set; } = string.Empty;

    [JsonPropertyName("Description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("DataAreaId")]
    public string DataAreaId { get; set; } = string.Empty;

    [JsonPropertyName("JournalType")]
    public string JournalType { get; set; } = string.Empty;

    [JsonPropertyName("PostingLayer")]
    public string PostingLayer { get; set; } = "Current";
}
