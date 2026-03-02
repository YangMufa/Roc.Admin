using System.Reflection;
using System.Text;
using System.Text.Json;
using IGeekFan.AspNetCore.Knife4jUI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Roc.Admin.Application;
using Roc.Admin.Infrastructure;
using Roc.Admin.Infrastructure.Options;
using Roc.Admin.WebApi.Models;
using Scalar.AspNetCore;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Roc.Admin.WebApi;

public class Program {
    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        // Loading Controller
        builder.Services.AddControllers();
        
        // CORS配置
        var corsUrls = builder.Configuration.GetValue<string>("CorsUrls") ?? string.Empty;
        var corsAllowAny = builder.Configuration.GetValue<bool?>("CorsAllowAny") ?? false;
        var corsOrigins = corsUrls.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        builder.Services.AddCors(options => {
            options.AddPolicy("Default", policy => {
                if (corsAllowAny || corsOrigins.Contains("*")) {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                } else {
                    if (corsOrigins.Length > 0) {
                        policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
                    } else {
                        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                    }
                }
            });
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = key,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                options.Events = new JwtBearerEvents {
                    OnChallenge = context => {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status200OK;
                        context.Response.ContentType = "application/json; charset=utf-8";
                        var payload = JsonSerializer.Serialize(new ApiResponse<string> {
                            Code = "8115",
                            Message = "登录过期",
                            Data = null
                        });
                        return context.Response.WriteAsync(payload);
                    }
                };
            });

        builder.Services.AddAuthorization();

        builder.Services.AddSwaggerGen(c => {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Roc.Admin", Version = "v1" });
            c.AddServer(new OpenApiServer {Url = "",Description = "Roc.Admin 文档"});
            c.CustomOperationIds(apiDesc => {
                var controllerAction = apiDesc.ActionDescriptor as ControllerActionDescriptor;
                var controller = controllerAction?.ControllerName ?? "Unknown";
                var action = controllerAction?.ActionName ?? "Unknown";
                return controller + "-" + action;
            });
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment()) {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseKnife4UI(c => {
                c.RoutePrefix = ""; // 根路径演示UI
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Roc.Admin.WebApi");
            });
        }

        app.UseRouting();
        app.UseCors("Default");
        app.Use(async (context, next) => {
            var host = context.Request.Host.Host;
            var isLocal = host == "localhost" || host == "127.0.0.1";
            if (!isLocal && context.Request.Scheme == "http") {
                var httpsUrl = "https://" + context.Request.Host + context.Request.PathBase + context.Request.Path + context.Request.QueryString;
                context.Response.StatusCode = StatusCodes.Status307TemporaryRedirect;
                context.Response.Headers.Location = httpsUrl;
                return;
            }
            await next();
        });
        
        app.UseAuthentication();
        app.UseAuthorization();
        // Use Controlle Middleware
        app.MapControllers().RequireCors("Default");

        app.Run();
    }
}
