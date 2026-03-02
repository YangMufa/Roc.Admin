using Roc.Admin.Domain.Entities;

namespace Roc.Admin.Domain.IRepositories;

public interface IMenuRepository {
    Task<IReadOnlyList<Menu>> GetMenusByRoleNamesAsync(string roleName, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Menu>> GetConstantMenusAsync(CancellationToken cancellationToken = default);
    Task<bool> IsRouteExistAsync(string routeName, CancellationToken cancellationToken = default);
}
