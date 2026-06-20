namespace D365.MockApi.Cli;

using System.Text.Json;

public static class Defaults
{
    private static readonly JsonSerializerOptions _pretty = new() { WriteIndented = true };

    public static string JournalHeader() => JsonSerializer.Serialize(new
    {
        JournalName  = "GenJrn",
        Description  = $"CLI test — {DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss}Z",
        DataAreaId   = "LYSE",
        JournalType  = "Daily",
        PostingLayer = "Current"
    }, _pretty);

    public static string JournalLine(string? batchNumber = null) => JsonSerializer.Serialize(new
    {
        JournalBatchNumber          = batchNumber ?? "00001",
        AccountType                 = "Ledger",
        LedgerDimensionAccount      = "110110",
        TransDate                   = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        Txt                         = "CLI test line",
        AmountCurDebit              = 1000.00m,
        AmountCurCredit             = 0m,
        CurrencyCode                = "NOK",
        OffsetAccountType           = "Ledger",
        OffsetLedgerDimensionAccount= "200200",
        Voucher                     = $"CLI-{DateTime.UtcNow:yyyyMMddHHmmss}"
    }, _pretty);

    public static string ResolveBody(string? raw)
    {
        if (raw is null) return "";
        if (raw.StartsWith('@'))
        {
            var path = raw[1..];
            if (!File.Exists(path))
                throw new FileNotFoundException($"Body file not found: {path}");
            return File.ReadAllText(path);
        }
        return raw;
    }
}
