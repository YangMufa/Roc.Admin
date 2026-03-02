namespace Roc.Admin.Domain.Entities;

public class Menu {
    public long Id { get; set; }
    public long ParentId { get; set; }
    public string MenuType { get; set; } = "1";
    public string MenuName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string RoutePath { get; set; } = string.Empty;
    public string? Component { get; set; }
    public string Icon { get; set; } = string.Empty;
    public string IconType { get; set; } = "1";
    public string? I18nKey { get; set; }
    public int OrderNum { get; set; }
    public bool KeepAlive { get; set; }
    public bool Constant { get; set; }
    public string? Href { get; set; }
    public bool HideInMenu { get; set; }
    public string? ActiveMenu { get; set; }
    public bool MultiTab { get; set; }
    public int? FixedIndexInTab { get; set; }
    public string? QueryJson { get; set; }
    public string? ButtonsJson { get; set; }
    public string Status { get; set; } = "1";
}
