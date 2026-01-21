using CardDb.Application.Models;

namespace CardDb.Application.Interfaces;

public interface IUserCardService
{
    Task<UserCardDto> AddOrUpdateAsync(
        string userId,
        Guid cardId,
        Guid? cardPrintId,
        int quantity,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<UserCardDto>> GetForUserAsync(string userId, CancellationToken cancellationToken);
}
