using SqlSugar;

namespace Roc.Admin.Infrastructure.Persistence.Models;

[SugarTable("menus")]
public class MenuRecord {
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "id")]
    public long ParentId { get; set; }

    [SugarColumn(ColumnName = "menu_type", Length = 1)]
    public string MenuType { get; set; } = "1";

    [SugarColumn(ColumnName = "menu_name", Length = 100)]
    public string MenuName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "route_name", Length = 100)]
    public string RouteName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "route_path", Length = 200)]
    public string RoutePath { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "component", Length = 200, IsNullable = true)]
    public string? Component { get; set; }

    [SugarColumn(ColumnName = "icon", Length = 100)]
    public string Icon { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "icon_type", Length = 1)]
    public string IconType { get; set; } = "1";

    [SugarColumn(ColumnName = "i18n_key", Length = 100, IsNullable = true)]
    public string? I18nKey { get; set; }

    [SugarColumn(ColumnName = "order_num")]
    public int OrderNum { get; set; }

    [SugarColumn(ColumnName = "keep_alive")]
    public bool KeepAlive { get; set; }

    [SugarColumn(ColumnName = "constant")]
    public bool Constant { get; set; }

    [SugarColumn(ColumnName = "href", Length = 300, IsNullable = true)]
    public string? Href { get; set; }

    [SugarColumn(ColumnName = "hide_in_menu")]
    public bool HideInMenu { get; set; }

    [SugarColumn(ColumnName = "active_menu", Length = 100, IsNullable = true)]
    public string? ActiveMenu { get; set; }

    [SugarColumn(ColumnName = "multi_tab")]
    public bool MultiTab { get; set; }

    [SugarColumn(ColumnName = "fixed_index_in_tab", IsNullable = true)]
    public int? FixedIndexInTab { get; set; }

    [SugarColumn(ColumnName = "query", IsNullable = true)]
    public string? QueryJson { get; set; }

    [SugarColumn(ColumnName = "buttons", IsNullable = true)]
    public string? ButtonsJson { get; set; }

    [SugarColumn(ColumnName = "status", Length = 1)]
    public string Status { get; set; } = "1";
}
