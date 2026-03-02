namespace Roc.Admin.Domain.Entities;

public class User {
    public int Id { get; set; }
    public string LoginName { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public short Gender { get; set; } = 0;
    public string PasswordHash { get; set; } = string.Empty;
    public long? RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string Lang { get; set; } = "zh-CN";
    public long[] DeptIds { get; set; } = Array.Empty<long>();
    public bool Enable { get; set; } = true;
    public string? RefreshToken { get; set; }
    public long SequenceNumber { get; set; } = 0;
    public string? Remark { get; set; }
    public string? CreateName { get; set; }
    public DateTime CreateDate { get; set; }
    public string? ModifierName { get; set; }
    public DateTime? ModifyDate { get; set; }
}
