using Roc.Admin.Domain.Entities;
using Roc.Admin.Domain.IRepositories;
using Roc.Admin.Infrastructure.Persistence.Models;
using SqlSugar;

namespace Roc.Admin.Infrastructure.Repositories;

public class UserRepository : IUserRepository {

    private readonly ISqlSugarClient _db;

    public UserRepository(ISqlSugarClient db) {
        _db = db;
    }

    public async Task<User?> FindUserByLoginNameAsync(string loginName, CancellationToken cancellationToken = default) {
        var record = await _db.Queryable<UserRecord>().Where(x => x.LoginName == loginName).SingleAsync();
        return record == null ? null : Map(record);
    }

    public async Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) {
        var record = await _db.Queryable<UserRecord>().Where(x => x.RefreshToken == refreshToken).SingleAsync();
        return record == null ? null : Map(record);
    }

    public async Task UpdateRefreshTokenAsync(long id, string refreshToken, CancellationToken cancellationToken = default) {
        await _db.Updateable<UserRecord>()
            .SetColumns(x => x.RefreshToken == refreshToken)
            .Where(x => x.Id == id)
            .ExecuteCommandAsync();
    }

    public async Task<Dictionary<string, string>> UpdateUserLangAsync(int id, string loginName, string lang, CancellationToken cancellationToken = default) {
        
        await _db.Updateable<UserRecord>()
            .SetColumns(x => x.Lang == lang)
            .Where(x => x.Id == id &&  x.LoginName == loginName)
            .ExecuteCommandAsync();

        var records = await _db.Queryable<I18nRecord>()
            .Where(x => x.Lang == lang)
            .ToListAsync();

        return records
            .GroupBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.Last().Value);
    }

    private static User Map(UserRecord record) {
        return new User {
            Id = record.Id,
            LoginName = record.LoginName,
            Label = record.Label,
            Gender = record.Gender,
            PasswordHash = record.PasswordHash,
            RoleId = record.RoleId,
            RoleName = record.RoleName,
            PhoneNumber = record.PhoneNumber,
            Email = record.Email,
            Lang = record.Lang,
            DeptIds = record.DeptIds,
            Enable = record.Enable,
            RefreshToken = record.RefreshToken,
            SequenceNumber = record.SequenceNumber,
            Remark = record.Remark,
            CreateName = record.CreateName,
            CreateDate = record.CreateDate,
            ModifierName = record.ModifierName,
            ModifyDate = record.ModifyDate,
        };
    }
}
