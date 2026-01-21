using CardDb.Domain.Entities;

namespace CardDb.Application.Interfaces;

public interface ICardRepository
{
    Task<Card?> GetByExternalIdAsync(string externalId, CancellationToken cancellationToken);
    Task<Card?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task AddAsync(Card card, CancellationToken cancellationToken);
    Task UpdateAsync(Card card, CancellationToken cancellationToken);
}
