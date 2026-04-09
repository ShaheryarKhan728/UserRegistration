using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using UserRegistration.Application.Mappings;
using UserRegistration.Application.Validators;

namespace UserRegistration.Application
{
    /// <summary>
    /// Extension methods for registering application layer services in the dependency injection container.
    /// </summary>
    public static class ApplicationServiceExtensions
    {
        /// <summary>
        /// Adds application services to the dependency injection container.
        /// Registers MediatR, AutoMapper, and FluentValidation.
        /// </summary>
        /// <param name="services">The service collection to register services with.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register MediatR and its handlers
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(ApplicationServiceExtensions).Assembly);
            });

            // Register AutoMapper using the extension method
            // Note: This uses the AutoMapper.Extensions.Microsoft.DependencyInjection package
            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            // Register FluentValidation validators
            services.AddValidatorsFromAssemblyContaining<UserRequestDtoValidator>();

            return services;
        }
    }
}
