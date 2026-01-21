using CardDb.Domain.Entities;

namespace CardDb.Application.Interfaces;

public interface ICardSetRepository
{
    Task<CardSet?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<IReadOnlyList<CardSet>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(CardSet cardSet, CancellationToken cancellationToken);
    Task AddRangeAsync(IEnumerable<CardSet> cardSets, CancellationToken cancellationToken);
}
