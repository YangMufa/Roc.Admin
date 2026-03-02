using SqlSugar;

namespace Roc.Admin.Infrastructure.Persistence.Models;

[SugarTable("sys_i18n")]
public class I18nRecord {
    
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "lang", Length = 20)]
    public string Lang { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "key", Length = 200)]
    public string Key { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "value", Length = 1000)]
    public string Value { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "remark", IsNullable = true)]
    public string? Remark { get; set; }

    [SugarColumn(ColumnName = "create_name", Length = 50, IsNullable = true)]
    public string? CreateName { get; set; }

    [SugarColumn(ColumnName = "create_date")]
    public DateTime? CreateDate { get; set; }

    [SugarColumn(ColumnName = "modifier_name", Length = 50, IsNullable = true)]
    public string? ModifierName { get; set; }

    [SugarColumn(ColumnName = "modify_date", IsNullable = true)]
    public DateTime? ModifyDate { get; set; }
}
