namespace D365.MockApi.Controllers;

using System.Text.Json;
using D365.MockApi.Models;
using D365.MockApi.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>GL journal line OData-endepunkt (simulerer D365 FO <c>/data/LedgerJournalLines</c>).</summary>
[ApiController]
[Route("data")]
[Produces("application/json")]
public class LedgerJournalLinesController : ControllerBase
{
    private readonly IJournalService _journalService;

    public LedgerJournalLinesController(IJournalService journalService)
    {
        _journalService = journalService;
    }

    /// <summary>Opprett en ny GL journal line.</summary>
    /// <remarks>
    /// Logger hele request body til NDJSON-fil. <c>JournalBatchNumber</c> må matche
    /// et batch-nummer returnert fra et tidligere kall til <c>/data/LedgerJournalHeaders</c>.
    ///
    /// Eksempel request body:
    /// <code>
    /// {
    ///   "JournalBatchNumber":           "00001",
    ///   "AccountType":                  "Ledger",
    ///   "LedgerDimensionAccount":       "110110",
    ///   "TransDate":                    "2024-01-15",
    ///   "Txt":                          "Test posting",
    ///   "AmountCurDebit":               1000.00,
    ///   "AmountCurCredit":              0,
    ///   "CurrencyCode":                 "NOK",
    ///   "OffsetAccountType":            "Ledger",
    ///   "OffsetLedgerDimensionAccount": "200200",
    ///   "Voucher":                      "TEST-001"
    /// }
    /// </code>
    ///
    /// **TODO (Iterasjon 2):** Feltnavn er beste-gjetning — verifiser mot ekte D365 med
    /// <c>GET /data/LedgerJournalLines?$top=1</c>.
    /// </remarks>
    [HttpPost("LedgerJournalLines")]
    [ProducesResponseType(typeof(LedgerJournalLineResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Post([FromBody] JsonElement body)
    {
        var hasAuth = Request.Headers.ContainsKey("Authorization");
        var response = await _journalService.CreateLineAsync(body, hasAuth);
        return StatusCode(201, response);
    }
}
