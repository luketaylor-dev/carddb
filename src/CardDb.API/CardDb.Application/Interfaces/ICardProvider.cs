using CardDb.Application.Models;

namespace CardDb.Application.Interfaces;

public interface ICardProvider
{
    Task<CardProviderResult?> FetchByNameAsync(string name, CancellationToken cancellationToken);
    Task<CardProviderResult?> FetchByExternalIdAsync(string externalId, CancellationToken cancellationToken);
}
