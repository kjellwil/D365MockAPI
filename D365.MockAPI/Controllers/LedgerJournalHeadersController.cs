namespace D365.MockApi.Controllers;

using System.Text.Json;
using D365.MockApi.Models;
using D365.MockApi.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>GL journal header OData-endepunkt (simulerer D365 FO <c>/data/LedgerJournalHeaders</c>).</summary>
[ApiController]
[Route("data")]
[Produces("application/json")]
public class LedgerJournalHeadersController : ControllerBase
{
    private readonly IJournalService _journalService;

    public LedgerJournalHeadersController(IJournalService journalService)
    {
        _journalService = journalService;
    }

    /// <summary>Opprett en ny GL journal header.</summary>
    /// <remarks>
    /// Logger hele request body til NDJSON-fil. Returnerer et generert <c>JournalBatchNumber</c>
    /// som brukes ved påfølgende POST til <c>/data/LedgerJournalLines</c>.
    ///
    /// Eksempel request body:
    /// <code>
    /// {
    ///   "JournalName":  "GenJrn",
    ///   "Description":  "Test journal",
    ///   "DataAreaId":   "LYSE",
    ///   "JournalType":  "Daily",
    ///   "PostingLayer": "Current"
    /// }
    /// </code>
    ///
    /// **TODO (Iterasjon 2):** Feltnavn er beste-gjetning — verifiser mot ekte D365 med
    /// <c>GET /data/LedgerJournalHeaders?$top=1</c>.
    /// </remarks>
    [HttpPost("LedgerJournalHeaders")]
    [ProducesResponseType(typeof(LedgerJournalHeaderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Post([FromBody] JsonElement body)
    {
        var hasAuth = Request.Headers.ContainsKey("Authorization");
        var response = await _journalService.CreateHeaderAsync(body, hasAuth);
        return StatusCode(201, response);
    }
}
