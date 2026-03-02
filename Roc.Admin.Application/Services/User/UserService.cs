using Roc.Admin.Application.IServices;
using Roc.Admin.Application.Features.User.Models;
using Roc.Admin.Domain.IRepositories;
using Roc.Admin.Application.IServices;
using Roc.Admin.Domain.IRepositories;

namespace Roc.Admin.Application.Services;

public class UserService : IUserService {
    
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IMenuRepository _menuRepository;

    public UserService(IUserRepository userRepository, IPasswordHasherService passwordHasher, ITokenService tokenService) {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResult> LoginAsync(string loginName, string password, CancellationToken cancellationToken = default) {
        var user = await _userRepository.FindUserByLoginNameAsync(loginName, cancellationToken);
        if (user == null || !_passwordHasher.Verify(user.PasswordHash, password)) {
            throw new InvalidOperationException("用户名或密码错误");
        }

        var token = _tokenService.CreateToken(user);
        var refreshToken = _tokenService.CreateRefreshToken();
        await _userRepository.UpdateRefreshTokenAsync(user.Id, refreshToken, cancellationToken);

        return new LoginResult(token, refreshToken);
    }

    public async Task<UserInfo> GetUserAsync(string loginName, CancellationToken cancellationToken = default) {
        var user = await _userRepository.FindUserByLoginNameAsync(loginName, cancellationToken);
        if (user == null) {
            throw new InvalidOperationException("用户不存在");
        }
        return new UserInfo(
            user.Id,
            user.LoginName,
            user.Label,
            user.Gender,
            user.RoleId,
            user.RoleName,
            user.PhoneNumber,
            user.Email,
            user.Lang,
            user.DeptIds,
            user.Enable,
            user.SequenceNumber,
            user.Remark
        );
    }

    public async Task<LoginResult> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) {
        var user = await _userRepository.FindByRefreshTokenAsync(refreshToken, cancellationToken);
        if (user == null) {
            throw new InvalidOperationException("刷新令牌无效");
        }

        var token = _tokenService.CreateToken(user);
        var nextRefreshToken = _tokenService.CreateRefreshToken();
        await _userRepository.UpdateRefreshTokenAsync(user.Id, nextRefreshToken, cancellationToken);

        return new LoginResult(token, nextRefreshToken);
    }
    
    public async Task<Dictionary<string,string>> UpdateUserLangAsync(int id, string loginName, string lang, CancellationToken cancellationToken = default) {
        
        var user = await _userRepository.FindUserByLoginNameAsync(loginName, cancellationToken);
        if (user == null) {
            throw new InvalidOperationException("用户不存在");
        }

        var data = await _userRepository.UpdateUserLangAsync(id, loginName, lang, cancellationToken);

        return data;
    }
}
