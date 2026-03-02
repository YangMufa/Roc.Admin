using Roc.Admin.Application.Features.User.Models;

namespace Roc.Admin.Application.IServices;

public interface II18nService {
    Task<Dictionary<string,string>> GetI18nAsync(string lang, CancellationToken cancellationToken = default);
}
