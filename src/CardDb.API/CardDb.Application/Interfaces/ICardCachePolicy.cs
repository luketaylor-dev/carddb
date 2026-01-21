using CardDb.Domain.Entities;

namespace CardDb.Application.Interfaces;

public interface ICardCachePolicy
{
    bool ShouldRefresh(Card card, DateTimeOffset now);
    DateTimeOffset GetNextRefreshAt(DateTimeOffset now);
}
