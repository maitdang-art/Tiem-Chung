using Microsoft.AspNetCore.Authorization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TiemChung.Api.Hubs;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Options;
using TiemChung.Infrastructure.Security;

namespace TiemChung.Api.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // Lỗi validate DataAnnotations -> cùng định dạng ApiErrorResponse với lỗi nghiệp vụ
        services.Configure<ApiBehaviorOptions>(o => o.InvalidModelStateResponseFactory = ctx =>
        {
            var errors = ctx.ModelState.Where(x => x.Value?.Errors.Count > 0).ToDictionary(
                x => JsonNamingPolicy.CamelCase.ConvertName(x.Key), x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
            return new BadRequestObjectResult(new ApiErrorResponse
            {
                StatusCode = 400,
                Message = errors.Values.SelectMany(e => e).FirstOrDefault() ?? "Dữ liệu không hợp lệ.",
                Errors = errors,
                TraceId = ctx.HttpContext.TraceIdentifier,
            });
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSignalR();
        services.AddSingleton<IRealtimeNotifier, SignalRRealtimeNotifier>();
        services.AddOpenApi();
        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var jwt = config.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();
        if (jwt.Secret.Length < 32)
            throw new InvalidOperationException("Jwt:Secret phải dài tối thiểu 32 ký tự (đặt bằng dotnet user-secrets).");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false; // giữ nguyên tên claim "sub", "role", "maCoSo"
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                RoleClaimType = JwtTokenService.ClaimVaiTro,
                NameClaimType = "name",
                ClockSkew = TimeSpan.FromSeconds(30),
            };
            // SignalR (WebSocket) không gửi được header Authorization -> đọc token từ query string
            o.Events = new JwtBearerEvents
            {
                OnMessageReceived = ctx =>
                {
                    var token = ctx.Request.Query["access_token"];
                    if (!string.IsNullOrEmpty(token) && ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        ctx.Token = token;
                    return Task.CompletedTask;
                },
            };
        });
        // Mặc định mọi endpoint phải đăng nhập: endpoint công khai phải ghi rõ [AllowAnonymous],
        // quên gắn [Authorize] không làm lộ API
        services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        return services;
    }

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration config)
    {
        var origins = config.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173"];
        return services.AddCors(o => o.AddDefaultPolicy(p =>
            p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
    }
}
