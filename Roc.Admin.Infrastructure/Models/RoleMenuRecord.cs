using SqlSugar;

namespace Roc.Admin.Infrastructure.Persistence.Models;

[SugarTable("sys_role_menu_auth")]
public class RoleMenuRecord {
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "role_name", Length = 50)]
    public string RoleName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "id")]
    public long MenuId { get; set; }
}
