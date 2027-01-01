using LiteBus.Commands;
using LiteBus.Events;
using LiteBus.Extensions.Microsoft.DependencyInjection;
using LiteBus.Messaging;
using LiteBus.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace JWTDEMO.Application;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication()
        {
            var currentAssembly = typeof(DependencyInjection).Assembly;

            services.AddLiteBus(liteBus =>
            {              

                liteBus.AddMessaging(_ => { });
                liteBus.AddCommands(commands => commands.RegisterFromAssembly(currentAssembly));
                liteBus.AddQueries(queries => queries.RegisterFromAssembly(currentAssembly));
                liteBus.AddEvents(events => events.RegisterFromAssembly(currentAssembly));
            });

            return services;
        }
    }
}
