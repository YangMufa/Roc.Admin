using Roc.Admin.Domain.Entities;
using Roc.Admin.Domain.IRepositories;
using Roc.Admin.Infrastructure.Persistence.Models;
using SqlSugar;

namespace Roc.Admin.Infrastructure.Repositories;

public class MenuRepository : IMenuRepository {
    private readonly ISqlSugarClient _db;

    public MenuRepository(ISqlSugarClient db) {
        _db = db;
    }

    public async Task<IReadOnlyList<Menu>> GetMenusByRoleNamesAsync(string roleName, CancellationToken cancellationToken = default) {
        if (string.IsNullOrEmpty(roleName)) {
            return Array.Empty<Menu>();
        }

        var records = await _db.Queryable<MenuRecord, RoleMenuRecord>((m, rm) => m.Id == rm.MenuId)
            .Where((m, rm) => rm.RoleName == roleName && m.Status == "1")
            .Select(m => m)
            .Distinct()
            .ToListAsync();

        return records.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<Menu>> GetConstantMenusAsync(CancellationToken cancellationToken = default) {
        var records = await _db.Queryable<MenuRecord>()
            .Where(m => m.Constant && m.Status == "1")
            .ToListAsync();

        return records.Select(Map).ToList();
    }

    public async Task<bool> IsRouteExistAsync(string routeName, CancellationToken cancellationToken = default) {
        return await _db.Queryable<MenuRecord>().AnyAsync(m => m.RouteName == routeName && m.Status == "1");
    }

    private static Menu Map(MenuRecord record) {
        return new Menu {
            Id = record.Id,
            ParentId = record.ParentId,
            MenuType = record.MenuType,
            MenuName = record.MenuName,
            RouteName = record.RouteName,
            RoutePath = record.RoutePath,
            Component = record.Component,
            Icon = record.Icon,
            IconType = record.IconType,
            I18nKey = record.I18nKey,
            OrderNum = record.OrderNum,
            KeepAlive = record.KeepAlive,
            Constant = record.Constant,
            Href = record.Href,
            HideInMenu = record.HideInMenu,
            ActiveMenu = record.ActiveMenu,
            MultiTab = record.MultiTab,
            FixedIndexInTab = record.FixedIndexInTab,
            QueryJson = record.QueryJson,
            ButtonsJson = record.ButtonsJson,
            Status = record.Status
        };
    }
}
