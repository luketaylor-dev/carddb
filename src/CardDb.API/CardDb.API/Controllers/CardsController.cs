using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardDb.API.Controllers;

[ApiController]
[Route("cards")]
public class CardsController : ControllerBase
{
    private readonly ICardLookupService _cardLookupService;

    public CardsController(ICardLookupService cardLookupService)
    {
        _cardLookupService = cardLookupService;
    }

    [HttpGet("lookup")]
    [AllowAnonymous]
    public async Task<ActionResult<CardDetailsDto>> Lookup(
        [FromQuery] string? name,
        [FromQuery] string? id,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(id))
        {
            return BadRequest("Provide either name or id.");
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            var card = await _cardLookupService.LookupByNameAsync(name, cancellationToken);
            return card is null ? NotFound() : Ok(card);
        }

        var byId = await _cardLookupService.LookupByExternalIdAsync(id!, cancellationToken);
        return byId is null ? NotFound() : Ok(byId);
    }
}
