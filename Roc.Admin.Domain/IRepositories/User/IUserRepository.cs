using Roc.Admin.Domain.Entities;

namespace Roc.Admin.Domain.IRepositories;

public interface IUserRepository {
    Task<User?> FindUserByLoginNameAsync(string loginName, CancellationToken cancellationToken = default);
    Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task UpdateRefreshTokenAsync(long id, string refreshToken, CancellationToken cancellationToken = default);
    Task<Dictionary<string, string>> UpdateUserLangAsync(int id, string loginName, string lang, CancellationToken cancellationToken = default);
}
