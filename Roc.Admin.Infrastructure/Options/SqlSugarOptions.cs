namespace Roc.Admin.Infrastructure.Options;

public class SqlSugarOptions {
    public string ConnectionString { get; set; } = string.Empty;
    public string DbType { get; set; } = "PostgreSQL";
    public bool IsAutoCloseConnection { get; set; } = true;
}
