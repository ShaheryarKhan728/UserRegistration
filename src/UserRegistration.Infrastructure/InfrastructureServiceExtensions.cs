using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserRegistration.Domain.Repositories;
using UserRegistration.Infrastructure.Data;
using UserRegistration.Infrastructure.Repositories;

namespace UserRegistration.Infrastructure
{
    /// <summary>
    /// Extension methods for registering infrastructure services in the dependency injection container.
    /// </summary>
    public static class InfrastructureServiceExtensions
    {
        /// <summary>
        /// Adds infrastructure services to the dependency injection container.
        /// </summary>
        /// <param name="services">The service collection to register services with.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");

            // Register DbContext with SQL Server provider
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    sqlOptions.CommandTimeout(30);
                    sqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
                }));

            // Register Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }


        /// <summary>
        /// Adds infrastructure services for testing (uses InMemory database).
        /// Required: Tests project must add 'Microsoft.EntityFrameworkCore.InMemory' package.
        /// </summary>
        /// <param name="services">The service collection to register services with.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddInfrastructureServicesForTesting(this IServiceCollection services)
        {
            // Note: Register DbContext with InMemory provider in test project after adding EF Core InMemory package
            // services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("UserRegistrationTestDb"));
            
            // Register Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
