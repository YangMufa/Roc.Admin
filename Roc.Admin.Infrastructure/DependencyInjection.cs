using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Roc.Admin.Domain.IRepositories;
using Roc.Admin.Infrastructure.Options;
using SqlSugar;
using Roc.Admin.Application.Services;
using Roc.Admin.Application.IServices;
using Roc.Admin.Infrastructure.Repositories;

namespace Roc.Admin.Infrastructure;

public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        services.AddSingleton(configuration.GetSection("SqlSugar").Get<SqlSugarOptions>() ?? new SqlSugarOptions());
        services.AddSingleton(configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions());

        services.AddSingleton<ISqlSugarClient>(sp => {
            var options = sp.GetRequiredService<SqlSugarOptions>();
            var dbType = Enum.Parse<DbType>(options.DbType, true);
            var config = new ConnectionConfig {
                ConnectionString = options.ConnectionString,
                DbType = dbType,
                IsAutoCloseConnection = options.IsAutoCloseConnection,
                InitKeyType = InitKeyType.Attribute
            };
            return new SqlSugarScope(config);
        });
        
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<II18nRepository, I18nRepository>();
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        


        return services;
    }
}
