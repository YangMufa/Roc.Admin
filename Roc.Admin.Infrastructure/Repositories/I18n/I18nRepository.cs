using Roc.Admin.Domain.IRepositories;
using Roc.Admin.Infrastructure.Persistence.Models;
using SqlSugar;

namespace Roc.Admin.Infrastructure.Repositories;

public class I18nRepository : II18nRepository {
    
    private readonly ISqlSugarClient _db;

    public I18nRepository(ISqlSugarClient db) {
        _db = db;
    }
    
    public async Task<Dictionary<string, string>> GetI18nAsync(string lang, CancellationToken cancellationToken = default) {
        
        var records = await _db.Queryable<I18nRecord>()
            .Where(x => x.Lang == lang)
            .ToListAsync();

        return records
            .GroupBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.Last().Value);
    }
}
