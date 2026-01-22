using MyApp.Application;
using MyApp.Core;
using MyApp.Infrastructure;

namespace MyApp.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services, IConfiguration configuration)
        {
            // Register application services here
            services.AddApllicationDI()
                .AddInfrastructureDI()
                .AddCoreDI(configuration);

            return services;
        }

    }
}
