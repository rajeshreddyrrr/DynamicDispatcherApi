using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DynamicApiLibrary
{
    public static class RegisterLibraryDependencies
    {
        public static IServiceCollection AddDynamicApiLibrary(this IServiceCollection services)
        {
            services.AddSingleton<IActionRegistry, ActionRegistry>();
            services.AddScoped<IActionDispatcher, ActionDispatcher>();
            services.AddScoped<IValidatorFactory, ServiceProviderValidatorFactory>();
            return services;
        }
    }
}
