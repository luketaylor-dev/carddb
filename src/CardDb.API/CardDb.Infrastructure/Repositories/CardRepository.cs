using CardDb.Application.Interfaces;
using CardDb.Domain.Entities;
using CardDb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CardDb.Infrastructure.Repositories;

public class CardRepository : ICardRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CardRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Card?> GetByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        return _dbContext.Cards
            .Include(card => card.YugiohDetails)
            .Include(card => card.Prints)
            .ThenInclude(print => print.CardSet)
            .FirstOrDefaultAsync(card => card.ExternalId == externalId, cancellationToken);
    }

    public Task<Card?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return _dbContext.Cards
            .Include(card => card.YugiohDetails)
            .Include(card => card.Prints)
            .ThenInclude(print => print.CardSet)
            .FirstOrDefaultAsync(card => card.Name == name, cancellationToken);
    }

    public async Task AddAsync(Card card, CancellationToken cancellationToken)
    {
        await _dbContext.Cards.AddAsync(card, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Card card, CancellationToken cancellationToken)
    {
        if (_dbContext.Entry(card).State == EntityState.Detached)
        {
            _dbContext.Cards.Update(card);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
