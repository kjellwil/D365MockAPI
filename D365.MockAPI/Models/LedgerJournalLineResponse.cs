namespace D365.MockApi.Models;

using System.Text.Json.Serialization;

// TODO (Iteration 2): Verify ALL field names against real D365 environment.
// Run: GET /data/LedgerJournalLines?$top=1 against a live instance and reconcile.
public class LedgerJournalLineResponse
{
    [JsonPropertyName("@odata.context")]
    public string ODataContext { get; init; } = string.Empty;

    [JsonPropertyName("@odata.etag")]
    public string ODataEtag { get; init; } = string.Empty;

    [JsonPropertyName("JournalBatchNumber")]
    public string JournalBatchNumber { get; init; } = string.Empty;

    // TODO: D365 uses decimal for line sequence numbers (1.0000, 2.0000) — verify format
    [JsonPropertyName("LineNumber")]
    public decimal LineNumber { get; init; }

    // TODO: Verify enum values — "Ledger", "Customer", "Vendor", "Project", "FixedAssets", "Bank"
    [JsonPropertyName("AccountType")]
    public string AccountType { get; init; } = string.Empty;

    // TODO: Verify exact field name — might be "LedgerDimensionDisplayValue", "MainAccount", or compound dim field
    [JsonPropertyName("LedgerDimensionAccount")]
    public string LedgerDimensionAccount { get; init; } = string.Empty;

    // TODO: Verify date format — D365 OData v4 uses ISO 8601, but some fields use /Date(ticks)/
    [JsonPropertyName("TransDate")]
    public string TransDate { get; init; } = string.Empty;

    // TODO: Verify field name — might be "Description" rather than "Txt"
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

    // TODO: Verify exact field name — same uncertainty as LedgerDimensionAccount above
    [JsonPropertyName("OffsetLedgerDimensionAccount")]
    public string OffsetLedgerDimensionAccount { get; init; } = string.Empty;

    // TODO: Verify — might be "VoucherNumber"
    [JsonPropertyName("Voucher")]
    public string Voucher { get; init; } = string.Empty;

    // TODO: Verify — might be "DataAreaId" rather than "Company"
    [JsonPropertyName("Company")]
    public string Company { get; init; } = string.Empty;

    [JsonPropertyName("Posted")]
    public bool Posted { get; init; } = false;
}
