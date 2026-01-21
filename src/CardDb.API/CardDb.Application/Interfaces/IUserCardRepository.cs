using CardDb.Domain.Entities;

namespace CardDb.Application.Interfaces;

public interface IUserCardRepository
{
    Task<UserCard?> GetAsync(
        string userId,
        Guid cardId,
        Guid? cardPrintId,
        CancellationToken cancellationToken);
    Task AddAsync(UserCard userCard, CancellationToken cancellationToken);
    Task UpdateAsync(UserCard userCard, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserCard>> GetForUserAsync(string userId, CancellationToken cancellationToken);
}
