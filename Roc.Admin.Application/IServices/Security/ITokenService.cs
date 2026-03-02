namespace Roc.Admin.Application.IServices;

public interface ITokenService {
    string CreateToken(Roc.Admin.Domain.Entities.User user);
    string CreateRefreshToken();
}
