using Microsoft.Extensions.DependencyInjection;
using Roc.Admin.Application.IServices;
using Roc.Admin.Application.Services;

namespace Roc.Admin.Application;

public static class DependencyInjection {
    public static IServiceCollection AddApplication(this IServiceCollection services) {
        services.AddScoped<IUserService, UserService>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<II18nService, I18nService>();
        return services;
    }
}
