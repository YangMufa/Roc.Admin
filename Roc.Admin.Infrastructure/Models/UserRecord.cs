using SqlSugar;

namespace Roc.Admin.Infrastructure.Persistence.Models;

[SugarTable("sys_user")]
public class UserRecord {
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "login_name", Length = 50)]
    public string LoginName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "label", Length = 50)]
    public string Label { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "gender")]
    public short Gender { get; set; } = 0;

    [SugarColumn(ColumnName = "password_hash", Length = 255)]
    public string PasswordHash { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "role_id")]
    public long? RoleId { get; set; }

    [SugarColumn(ColumnName = "role_name", Length = 50, IsNullable = true)]
    public string? RoleName { get; set; }

    [SugarColumn(ColumnName = "phone_number", Length = 20, IsNullable = true)]
    public string? PhoneNumber { get; set; }

    [SugarColumn(ColumnName = "email", Length = 100, IsNullable = true)]
    public string? Email { get; set; }

    [SugarColumn(ColumnName = "lang", Length = 10)]
    public string Lang { get; set; } = "zh-CN";

    [SugarColumn(ColumnName = "dept_ids")]
    public long[] DeptIds { get; set; } = Array.Empty<long>();

    [SugarColumn(ColumnName = "enable")]
    public bool Enable { get; set; } = true;

    [SugarColumn(ColumnName = "refresh_token", IsNullable = true)]
    public string? RefreshToken { get; set; }

    [SugarColumn(ColumnName = "sequence_number")]
    public long SequenceNumber { get; set; } = 0;

    [SugarColumn(ColumnName = "remark", IsNullable = true)]
    public string? Remark { get; set; }

    [SugarColumn(ColumnName = "create_name", Length = 50, IsNullable = true)]
    public string? CreateName { get; set; }

    [SugarColumn(ColumnName = "create_date")]
    public DateTime CreateDate { get; set; }

    [SugarColumn(ColumnName = "modifier_name", Length = 50, IsNullable = true)]
    public string? ModifierName { get; set; }

    [SugarColumn(ColumnName = "modify_date", IsNullable = true)]
    public DateTime? ModifyDate { get; set; }
}
