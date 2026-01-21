using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using CardDb.Domain.Entities;
using CardDb.Domain.Enums;

namespace CardDb.Application.Services;

public class CardLookupService : ICardLookupService
{
    private readonly ICardRepository _cardRepository;
    private readonly ICardSetRepository _cardSetRepository;
    private readonly ICardProvider _cardProvider;
    private readonly ICardCachePolicy _cachePolicy;

    public CardLookupService(
        ICardRepository cardRepository,
        ICardSetRepository cardSetRepository,
        ICardProvider cardProvider,
        ICardCachePolicy cachePolicy)
    {
        _cardRepository = cardRepository;
        _cardSetRepository = cardSetRepository;
        _cardProvider = cardProvider;
        _cachePolicy = cachePolicy;
    }

    public async Task<CardDetailsDto?> LookupByNameAsync(string name, CancellationToken cancellationToken)
    {
        var card = await _cardRepository.GetByNameAsync(name, cancellationToken);
        return await LookupInternalAsync(card, () => _cardProvider.FetchByNameAsync(name, cancellationToken), cancellationToken);
    }

    public async Task<CardDetailsDto?> LookupByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        var card = await _cardRepository.GetByExternalIdAsync(externalId, cancellationToken);
        return await LookupInternalAsync(card, () => _cardProvider.FetchByExternalIdAsync(externalId, cancellationToken), cancellationToken);
    }

    private async Task<CardDetailsDto?> LookupInternalAsync(
        Card? existingCard,
        Func<Task<CardProviderResult?>> providerFetch,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        if (existingCard is not null && !_cachePolicy.ShouldRefresh(existingCard, now))
        {
            return Map(existingCard);
        }

        var providerResult = await providerFetch();
        if (providerResult is null)
        {
            return existingCard is null ? null : Map(existingCard);
        }

        var card = existingCard ?? new Card
        {
            Id = Guid.NewGuid(),
            CreatedAt = now
        };

        card.GameType = providerResult.GameType;
        card.Name = providerResult.Name;
        card.ExternalId = providerResult.ExternalId;
        card.Description = providerResult.Description;
        card.ImageUrl = providerResult.ImageUrl;
        card.SourceUrl = providerResult.SourceUrl;
        card.LastFetchedAt = now;
        card.NextRefreshAt = _cachePolicy.GetNextRefreshAt(now);
        card.UpdatedAt = now;

        if (providerResult.GameType == GameType.Yugioh && providerResult.YugiohDetails is not null)
        {
            card.YugiohDetails ??= new YugiohCardDetail { CardId = card.Id };
            card.YugiohDetails.Type = providerResult.YugiohDetails.Type;
            card.YugiohDetails.FrameType = providerResult.YugiohDetails.FrameType;
            card.YugiohDetails.Race = providerResult.YugiohDetails.Race;
            card.YugiohDetails.Attribute = providerResult.YugiohDetails.Attribute;
            card.YugiohDetails.Level = providerResult.YugiohDetails.Level;
            card.YugiohDetails.Rank = providerResult.YugiohDetails.Rank;
            card.YugiohDetails.Atk = providerResult.YugiohDetails.Atk;
            card.YugiohDetails.Def = providerResult.YugiohDetails.Def;
            card.YugiohDetails.Link = providerResult.YugiohDetails.Link;
            card.YugiohDetails.LinkMarkers = providerResult.YugiohDetails.LinkMarkers;
            card.YugiohDetails.Scale = providerResult.YugiohDetails.Scale;
            card.YugiohDetails.Archetype = providerResult.YugiohDetails.Archetype;
        }

        var cardSetMap = new Dictionary<string, CardSet>(StringComparer.OrdinalIgnoreCase);
        foreach (var setDto in providerResult.CardSets)
        {
            if (string.IsNullOrWhiteSpace(setDto.Code))
            {
                continue;
            }

            var existingSet = await _cardSetRepository.GetByCodeAsync(setDto.Code, cancellationToken);
            if (existingSet is null)
            {
                existingSet = new CardSet
                {
                    Id = Guid.NewGuid(),
                    GameType = setDto.GameType,
                    Name = setDto.Name,
                    Code = setDto.Code,
                    ReleaseDate = setDto.ReleaseDate
                };
                await _cardSetRepository.AddAsync(existingSet, cancellationToken);
            }

            cardSetMap[existingSet.Code] = existingSet;
        }

        if (card.Prints.Count == 0)
        {
            foreach (var print in providerResult.Prints)
            {
                if (!cardSetMap.TryGetValue(print.SetCode, out var cardSet))
                {
                    continue;
                }

                card.Prints.Add(new CardPrint
                {
                    Id = Guid.NewGuid(),
                    CardId = card.Id,
                    CardSetId = cardSet.Id,
                    CardSet = cardSet,
                    Rarity = print.Rarity,
                    RarityCode = print.RarityCode,
                    Price = print.Price
                });
            }
        }

        if (existingCard is null)
        {
            await _cardRepository.AddAsync(card, cancellationToken);
        }
        else
        {
            await _cardRepository.UpdateAsync(card, cancellationToken);
        }

        return Map(card);
    }

    private static CardDetailsDto Map(Card card)
    {
        return new CardDetailsDto
        {
            Id = card.Id,
            GameType = card.GameType,
            Name = card.Name,
            ExternalId = card.ExternalId,
            Description = card.Description,
            SourceUrl = card.SourceUrl,
            ImageUrl = card.ImageUrl,
            YugiohDetails = card.YugiohDetails is null ? null : new YugiohCardDetailDto
            {
                Type = card.YugiohDetails.Type,
                FrameType = card.YugiohDetails.FrameType,
                Race = card.YugiohDetails.Race,
                Attribute = card.YugiohDetails.Attribute,
                Level = card.YugiohDetails.Level,
                Rank = card.YugiohDetails.Rank,
                Atk = card.YugiohDetails.Atk,
                Def = card.YugiohDetails.Def,
                Link = card.YugiohDetails.Link,
                LinkMarkers = card.YugiohDetails.LinkMarkers,
                Scale = card.YugiohDetails.Scale,
                Archetype = card.YugiohDetails.Archetype
            },
            Prints = card.Prints.Select(print => new CardPrintDto
            {
                Id = print.Id,
                CardSetId = print.CardSetId,
                SetCode = print.CardSet.Code,
                SetName = print.CardSet.Name,
                Rarity = print.Rarity,
                RarityCode = print.RarityCode,
                Price = print.Price
            }).ToList()
        };
    }
}
