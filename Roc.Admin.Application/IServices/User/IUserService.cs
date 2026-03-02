using Roc.Admin.Application.Features.User.Models;

namespace Roc.Admin.Application.IServices;

public interface IUserService {
    Task<LoginResult> LoginAsync(string loginName, string password, CancellationToken cancellationToken = default);
    Task<LoginResult> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<UserInfo> GetUserAsync(string loginName, CancellationToken cancellationToken = default);
    Task<Dictionary<string,string>> UpdateUserLangAsync(int id, string loginName, string lang, CancellationToken cancellationToken = default);
}
