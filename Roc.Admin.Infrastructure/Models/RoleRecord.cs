using SqlSugar;

namespace Roc.Admin.Infrastructure.Persistence.Models;

[SugarTable("sys_role")]
public class RoleRecord {
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "name", Length = 50)]
    public string RoleName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "enable")]
    public bool? Enable { get; set; } = true;

    [SugarColumn(ColumnName = "sequence_number", Length = 64, IsNullable = true)]
    public string? SequenceNumber { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "remark", Length = 100, IsNullable = true)]
    public string? Remark { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "create_name", Length = 50, IsNullable = true)]
    public string? CreateName { get; set; }

    [SugarColumn(ColumnName = "create_date")]
    public DateTime CreateDate { get; set; }

    [SugarColumn(ColumnName = "modifier_name", Length = 50, IsNullable = true)]
    public string? ModifierName { get; set; }

    [SugarColumn(ColumnName = "modify_date", IsNullable = true)]
    public DateTime? ModifyDate { get; set; }
}