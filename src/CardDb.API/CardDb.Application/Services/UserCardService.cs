using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using CardDb.Domain.Entities;

namespace CardDb.Application.Services;

public class UserCardService : IUserCardService
{
    private readonly IUserCardRepository _userCardRepository;

    public UserCardService(IUserCardRepository userCardRepository)
    {
        _userCardRepository = userCardRepository;
    }

    public async Task<UserCardDto> AddOrUpdateAsync(
        string userId,
        Guid cardId,
        Guid? cardPrintId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var existing = await _userCardRepository.GetAsync(userId, cardId, cardPrintId, cancellationToken);

        if (existing is null)
        {
            var userCard = new UserCard
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CardId = cardId,
                CardPrintId = cardPrintId,
                Quantity = quantity,
                CreatedAt = now,
                UpdatedAt = now
            };

            await _userCardRepository.AddAsync(userCard, cancellationToken);
            var created = await _userCardRepository.GetAsync(userId, cardId, cardPrintId, cancellationToken);
            return created is null ? Map(userCard) : Map(created);
        }

        existing.Quantity = quantity;
        existing.UpdatedAt = now;
        await _userCardRepository.UpdateAsync(existing, cancellationToken);

        var updated = await _userCardRepository.GetAsync(userId, cardId, cardPrintId, cancellationToken);
        return updated is null ? Map(existing) : Map(updated);
    }

    public async Task<IReadOnlyList<UserCardDto>> GetForUserAsync(string userId, CancellationToken cancellationToken)
    {
        var userCards = await _userCardRepository.GetForUserAsync(userId, cancellationToken);
        return userCards.Select(Map).ToList();
    }

    private static UserCardDto Map(UserCard userCard)
    {
        return new UserCardDto
        {
            Id = userCard.Id,
            CardId = userCard.CardId,
            CardSetId = userCard.CardSetId,
            CardPrintId = userCard.CardPrintId,
            Quantity = userCard.Quantity,
            CardName = userCard.Card?.Name ?? string.Empty,
            CardSetName = userCard.CardSet?.Name,
            CardRarity = userCard.CardPrint?.Rarity
        };
    }
}
