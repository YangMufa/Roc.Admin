namespace Roc.Admin.Application.Features.User.Models;

public record UserInfo(
    long Id,
    string LoginName,
    string Label,
    short Gender,
    long? RoleId,
    string RoleName,
    string? PhoneNumber,
    string? Email,
    string Lang,
    long[] DeptIds,
    bool Enable,
    long SequenceNumber,
    string? Remark
 );