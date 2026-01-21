using CardDb.Infrastructure.Data;

namespace CardDb.API.Auth;

public interface ITokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user, CancellationToken cancellationToken);
}
