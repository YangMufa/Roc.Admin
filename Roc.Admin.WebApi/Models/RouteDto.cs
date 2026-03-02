namespace Roc.Admin.WebApi.Models;

public class RouteMetaDto {
    public string Title { get; init; } = string.Empty;
    public string? I18nKey { get; init; }
    public bool? KeepAlive { get; init; }
    public bool? Constant { get; init; }
    public int? Order { get; init; }
    public string? Href { get; init; }
    public bool? HideInMenu { get; init; }
    public string? ActiveMenu { get; init; }
    public bool? MultiTab { get; init; }
    public int? FixedIndexInTab { get; init; }
    public List<RouteQueryItemDto>? Query { get; init; }
    public string? Icon { get; init; }
    public string? LocalIcon { get; init; }
}

public class RouteQueryItemDto {
    public string Key { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}

public class MenuRouteDto {
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Path { get; init; } = string.Empty;
    public string? Component { get; init; }
    public RouteMetaDto Meta { get; init; } = new();
    public bool? Props { get; init; }
    public List<MenuRouteDto>? Children { get; init; }
}

public class UserRouteDto {
    public List<MenuRouteDto> Routes { get; init; } = [];
    public string Home { get; init; } = "home";
}
