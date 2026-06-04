using Microsoft.EntityFrameworkCore;
using Showroom.Data;

namespace Showroom.Extensions;

public static class ServiceCollectionExtensions
{
    private const string LocalFrontendCorsPolicy = "LocalFrontend";

    public static IServiceCollection AddShowroomApi(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddOpenApi();
        services.AddEndpointsApiExplorer();

        var connectionString = configuration.GetConnectionString("Showroom");

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<ShowroomDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddHealthChecks();
        }
        else
        {
            services.AddHealthChecks();
        }

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>();

        services.AddCors(options =>
        {
            options.AddPolicy(LocalFrontendCorsPolicy, policy =>
            {
                policy.WithOrigins(allowedOrigins is { Length: > 0 } ? allowedOrigins : ["http://localhost:4200"])
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }

    public static string GetLocalFrontendCorsPolicyName() => LocalFrontendCorsPolicy;
}
