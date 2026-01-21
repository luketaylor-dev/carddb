using CardDb.Application.Interfaces;
using CardDb.Domain.Entities;
using Microsoft.Extensions.Options;

namespace CardDb.Infrastructure.Caching;

public class CardCachePolicy : ICardCachePolicy
{
    private readonly CardCacheOptions _options;

    public CardCachePolicy(IOptions<CardCacheOptions> options)
    {
        _options = options.Value;
    }

    public bool ShouldRefresh(Card card, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(card.ImageUrl))
        {
            return true;
        }

        if (card.NextRefreshAt is null)
        {
            return true;
        }

        return card.NextRefreshAt <= now;
    }

    public DateTimeOffset GetNextRefreshAt(DateTimeOffset now)
    {
        return now.AddHours(_options.RefreshHours);
    }
}
