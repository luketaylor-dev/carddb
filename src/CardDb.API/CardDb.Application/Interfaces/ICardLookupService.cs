using CardDb.Application.Models;

namespace CardDb.Application.Interfaces;

public interface ICardLookupService
{
    Task<CardDetailsDto?> LookupByNameAsync(string name, CancellationToken cancellationToken);
    Task<CardDetailsDto?> LookupByExternalIdAsync(string externalId, CancellationToken cancellationToken);
}
