namespace D365.Client.Models;

using System.Text.Json.Serialization;

public class LedgerJournalLineRequest
{
    [JsonPropertyName("JournalBatchNumber")]
    public string JournalBatchNumber { get; set; } = string.Empty;

    [JsonPropertyName("AccountType")]
    public string AccountType { get; set; } = string.Empty;

    [JsonPropertyName("LedgerDimensionAccount")]
    public string LedgerDimensionAccount { get; set; } = string.Empty;

    [JsonPropertyName("TransDate")]
    public string TransDate { get; set; } = string.Empty;

    [JsonPropertyName("Txt")]
    public string Txt { get; set; } = string.Empty;

    [JsonPropertyName("AmountCurDebit")]
    public decimal AmountCurDebit { get; set; }

    [JsonPropertyName("AmountCurCredit")]
    public decimal AmountCurCredit { get; set; }

    [JsonPropertyName("CurrencyCode")]
    public string CurrencyCode { get; set; } = string.Empty;

    [JsonPropertyName("OffsetAccountType")]
    public string OffsetAccountType { get; set; } = string.Empty;

    [JsonPropertyName("OffsetLedgerDimensionAccount")]
    public string OffsetLedgerDimensionAccount { get; set; } = string.Empty;

    [JsonPropertyName("Company")]
    public string Company { get; set; } = string.Empty;
}
