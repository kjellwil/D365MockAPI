namespace D365.Client.Models;

using System.Text.Json.Serialization;

public class LedgerJournalLineResponse
{
    [JsonPropertyName("@odata.context")]
    public string ODataContext { get; init; } = string.Empty;

    [JsonPropertyName("@odata.etag")]
    public string ODataEtag { get; init; } = string.Empty;

    [JsonPropertyName("JournalBatchNumber")]
    public string JournalBatchNumber { get; init; } = string.Empty;

    [JsonPropertyName("LineNumber")]
    public decimal LineNumber { get; init; }

    [JsonPropertyName("AccountType")]
    public string AccountType { get; init; } = string.Empty;

    [JsonPropertyName("LedgerDimensionAccount")]
    public string LedgerDimensionAccount { get; init; } = string.Empty;

    [JsonPropertyName("TransDate")]
    public string TransDate { get; init; } = string.Empty;

    [JsonPropertyName("Txt")]
    public string Txt { get; init; } = string.Empty;

    [JsonPropertyName("AmountCurDebit")]
    public decimal AmountCurDebit { get; init; }

    [JsonPropertyName("AmountCurCredit")]
    public decimal AmountCurCredit { get; init; }

    [JsonPropertyName("CurrencyCode")]
    public string CurrencyCode { get; init; } = string.Empty;

    [JsonPropertyName("OffsetAccountType")]
    public string OffsetAccountType { get; init; } = string.Empty;

    [JsonPropertyName("OffsetLedgerDimensionAccount")]
    public string OffsetLedgerDimensionAccount { get; init; } = string.Empty;

    [JsonPropertyName("Voucher")]
    public string Voucher { get; init; } = string.Empty;

    [JsonPropertyName("Company")]
    public string Company { get; init; } = string.Empty;

    [JsonPropertyName("Posted")]
    public bool Posted { get; init; }
}
