using CardDb.Application.Interfaces;
using CardDb.Domain.Entities;
using CardDb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CardDb.Infrastructure.Repositories;

public class UserCardRepository : IUserCardRepository
{
    private readonly ApplicationDbContext _dbContext;

    public UserCardRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserCard?> GetAsync(
        string userId,
        Guid cardId,
        Guid? cardPrintId,
        CancellationToken cancellationToken)
    {
        return _dbContext.UserCards
            .Include(userCard => userCard.Card)
            .Include(userCard => userCard.CardSet)
            .Include(userCard => userCard.CardPrint)
            .FirstOrDefaultAsync(userCard =>
                    userCard.UserId == userId &&
                    userCard.CardId == cardId &&
                    userCard.CardPrintId == cardPrintId,
                cancellationToken);
    }

    public async Task AddAsync(UserCard userCard, CancellationToken cancellationToken)
    {
        await _dbContext.UserCards.AddAsync(userCard, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserCard userCard, CancellationToken cancellationToken)
    {
        _dbContext.UserCards.Update(userCard);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserCard>> GetForUserAsync(string userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCards
            .Include(userCard => userCard.Card)
            .Include(userCard => userCard.CardSet)
            .Include(userCard => userCard.CardPrint)
            .Where(userCard => userCard.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}
