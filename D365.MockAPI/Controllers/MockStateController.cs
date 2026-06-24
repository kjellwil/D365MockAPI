namespace D365.MockApi.Controllers;

using D365.MockApi.Models;
using D365.MockApi.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>Styrer mock-tilstand: feiltriggere, kall-statistikk og kall-logg.</summary>
[ApiController]
[Route("api/mock-state")]
[Produces("application/json")]
public class MockStateController : ControllerBase
{
    private readonly IMockStateService _stateService;
    private readonly IJournalStorageService _journalStorage;

    public MockStateController(IMockStateService stateService, IJournalStorageService journalStorage)
    {
        _stateService = stateService;
        _journalStorage = journalStorage;
    }

    /// <summary>Hent gjeldende mock-tilstand, kall-logg og journaler.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetState()
    {
        var (headers, lines) = _journalStorage.GetAll();
        return Ok(new
        {
            state = _stateService.GetState(),
            callLog = _stateService.GetCallLog(),
            journalHeaders = headers,
            journalLines = lines
        });
    }

    /// <summary>Full reset: nullstill alle feiltriggere, tellere, kall-logg og journaler.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ResetAll()
    {
        _stateService.ResetAll();
        _journalStorage.Clear();
        return Ok(new { message = "All state reset.", state = _stateService.GetState() });
    }

    /// <summary>Oppdater feiltriggere.</summary>
    /// <remarks>
    /// Begge felt er valgfrie — send bare de du vil endre.
    ///
    /// - <c>FailAllCalls: true</c> → alle endepunkter returnerer HTTP 500 inntil den settes til <c>false</c>.
    /// - <c>FailNextCall: true</c> → neste kall returnerer HTTP 500, flagget resettes automatisk etterpå.
    ///
    /// Endringer broadcastes til tilkoblede UI-klienter via SignalR.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(MockState), StatusCodes.Status200OK)]
    public IActionResult UpdateState([FromBody] UpdateStateRequest request)
    {
        if (request.FailAllCalls.HasValue)
            _stateService.SetFailAllCalls(request.FailAllCalls.Value);
        if (request.FailNextCall.HasValue)
            _stateService.SetFailNextCall(request.FailNextCall.Value);
        return Ok(_stateService.GetState());
    }
}

/// <summary>
/// Request body for å oppdatere feiltriggere.
/// <c>FailAllCalls: true</c> feiler alle kall. <c>FailNextCall: true</c> feiler bare neste kall og resettes automatisk.
/// Begge felt er valgfrie — send bare det du vil endre.
/// </summary>
public record UpdateStateRequest(bool? FailAllCalls, bool? FailNextCall);
