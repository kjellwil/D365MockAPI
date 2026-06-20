namespace D365.MockApi.Controllers;

using D365.MockApi.Models;
using D365.MockApi.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>Simulerer Entra ID client credentials token-endepunkt.</summary>
[ApiController]
public class TokenController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly ILogger<TokenController> _logger;

    public TokenController(ITokenService tokenService, ILogger<TokenController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>Hent mock JWT-token med tenant-ID-prefiks (matcher Entra ID-path).</summary>
    /// <remarks>
    /// Aksepterer hvilken som helst <c>client_id</c> / <c>client_secret</c> — ingen validering.
    /// Returnerer en dummy JWT som ikke er kryptografisk gyldig, men har korrekt shape.
    /// </remarks>
    /// <param name="tenantId">Azure AD tenant-ID (ignoreres, men inkludert for å matche ekte Entra ID-URL).</param>
    /// <param name="client_id">OAuth2 client ID (valgfri, brukes bare i dummy-token payload).</param>
    /// <param name="scope">Ønsket scope (valgfri).</param>
    /// <param name="grant_type">Grant type — forventet verdi er <c>client_credentials</c>.</param>
    [HttpPost("{tenantId}/oauth2/v2.0/token")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetTokenWithTenant(
        [FromRoute] string tenantId,
        [FromForm] string? client_id,
        [FromForm] string? scope,
        [FromForm] string? grant_type)
    {
        _logger.LogInformation(
            "Token request — tenantId={TenantId}, client_id={ClientId}, grant_type={GrantType}",
            tenantId, client_id, grant_type);

        return Ok(_tokenService.GenerateToken(client_id, scope));
    }

    /// <summary>Hent mock JWT-token uten tenant-ID-prefiks.</summary>
    /// <remarks>
    /// Praktisk alternativ for lokal testing der tenant-ID ikke er kjent.
    /// Aksepterer hvilken som helst <c>client_id</c> / <c>client_secret</c> — ingen validering.
    /// </remarks>
    /// <param name="client_id">OAuth2 client ID (valgfri).</param>
    /// <param name="scope">Ønsket scope (valgfri).</param>
    /// <param name="grant_type">Grant type — forventet verdi er <c>client_credentials</c>.</param>
    [HttpPost("oauth2/v2.0/token")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetToken(
        [FromForm] string? client_id,
        [FromForm] string? scope,
        [FromForm] string? grant_type)
    {
        _logger.LogInformation(
            "Token request — client_id={ClientId}, grant_type={GrantType}",
            client_id, grant_type);

        return Ok(_tokenService.GenerateToken(client_id, scope));
    }
}
