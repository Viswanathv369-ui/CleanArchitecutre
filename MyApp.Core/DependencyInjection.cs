using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services, IConfiguration configuration)
        {
            // Register application services here

            services.Configure<Options.ConnectionStringOptions>(configuration.GetSection(Options.ConnectionStringOptions.SectionName));
            return services;
        }

    }
}
