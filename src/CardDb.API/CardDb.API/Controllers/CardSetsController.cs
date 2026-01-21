using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardDb.API.Controllers;

[ApiController]
[Route("card-sets")]
public class CardSetsController : ControllerBase
{
    private readonly ICardSetRepository _cardSetRepository;

    public CardSetsController(ICardSetRepository cardSetRepository)
    {
        _cardSetRepository = cardSetRepository;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CardSetDto>>> GetAll(CancellationToken cancellationToken)
    {
        var sets = await _cardSetRepository.GetAllAsync(cancellationToken);
        var result = sets.Select(set => new CardSetDto
        {
            Id = set.Id,
            GameType = set.GameType,
            Name = set.Name,
            Code = set.Code,
            ReleaseDate = set.ReleaseDate
        }).ToList();

        return Ok(result);
    }
}
