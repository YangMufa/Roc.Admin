using Roc.Admin.Application.IServices;
using Roc.Admin.Domain.IRepositories;

namespace Roc.Admin.Application.Services;

public class I18nService : II18nService {
    
    private readonly II18nRepository _i18nRepository;

    public I18nService(II18nRepository i18nRepository) {
        _i18nRepository = i18nRepository;
    }

    public async Task<Dictionary<string,string>> GetI18nAsync(string lang, CancellationToken cancellationToken = default) {
        var  data = await _i18nRepository.GetI18nAsync(lang, cancellationToken);
        return data;
    }
}
