namespace Roc.Admin.Domain.IRepositories;

public interface II18nRepository {
    Task<Dictionary<string, string>> GetI18nAsync(string lang ,CancellationToken cancellationToken = default);
}
