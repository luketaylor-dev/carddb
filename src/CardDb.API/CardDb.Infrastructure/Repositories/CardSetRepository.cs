using CardDb.Application.Interfaces;
using CardDb.Domain.Entities;
using CardDb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CardDb.Infrastructure.Repositories;

public class CardSetRepository : ICardSetRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CardSetRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<CardSet?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return _dbContext.CardSets.FirstOrDefaultAsync(set => set.Code == code, cancellationToken);
    }

    public async Task<IReadOnlyList<CardSet>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.CardSets.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(CardSet cardSet, CancellationToken cancellationToken)
    {
        await _dbContext.CardSets.AddAsync(cardSet, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<CardSet> cardSets, CancellationToken cancellationToken)
    {
        await _dbContext.CardSets.AddRangeAsync(cardSets, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
