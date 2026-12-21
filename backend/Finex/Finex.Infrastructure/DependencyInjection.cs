using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Persistence;
using Finex.Application.Interfaces.Production;
using Finex.Application.Interfaces.Products;
using Finex.Application.Services.Products;
using Finex.Infrastructure.Persistence;
using Finex.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Finex.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFinexInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString, nameof(connectionString));

            services.AddDbContext<FinexDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(FinexDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);
                });
            });

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IFinexDbContext>(sp => sp.GetRequiredService<FinexDbContext>());

            services.AddSingleton<IProductSpecValidator, ProductSpecValidator>();
            services.AddSingleton<IProductFingerprintService, ProductFingerprintService>();
            services.AddSingleton<IDbExceptionClassifier, SqlServerDbExceptionClassifier>();

            services.AddSingleton<IReplayProtectionStore>(
                _ => new SqlServerReplayProtectionStore(connectionString));
            services.AddHostedService(sp => new HmacReplayNonceCleanupService(
                connectionString,
                sp.GetRequiredService<ILogger<HmacReplayNonceCleanupService>>()));

            return services;
        }
    }
}