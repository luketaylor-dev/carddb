using System.Security.Claims;
using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardDb.API.Controllers;

[ApiController]
[Route("users/me/cards")]
[Authorize]
public class UserCardsController : ControllerBase
{
    private readonly IUserCardService _userCardService;

    public UserCardsController(IUserCardService userCardService)
    {
        _userCardService = userCardService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserCardDto>>> GetMyCards(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var cards = await _userCardService.GetForUserAsync(userId, cancellationToken);
        return Ok(cards);
    }

    [HttpPost]
    public async Task<ActionResult<UserCardDto>> AddOrUpdate(
        [FromBody] UpsertUserCardRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _userCardService.AddOrUpdateAsync(
            userId,
            request.CardId,
            request.CardPrintId,
            request.Quantity,
            cancellationToken);

        return Ok(result);
    }
}

public record UpsertUserCardRequest(Guid CardId, Guid? CardPrintId, int Quantity);
