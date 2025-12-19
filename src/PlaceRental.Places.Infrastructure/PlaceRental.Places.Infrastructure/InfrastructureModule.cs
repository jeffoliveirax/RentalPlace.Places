using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlaceRental.Places.Core.Repositories;
using PlaceRental.Places.Infrastructure.Persistence.Repositories;
using PlaceRental.Places.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PlaceRental.Places.Infrastructure.Messaging;
using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PlaceRental.Places.Infrastructure.Integrations;

namespace PlaceRental.Places.Infrastructure
{
    public static class InfrastructureModule
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration
            )
        {
            services
                .AddData(configuration)
                .AddRepositories()
                .AddBus()
                .AddConsulConfig(configuration)
                .AddIntegrationServices();

            return services;
        }

        private static IServiceCollection AddData(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            //services.AddDbContext<PlaceRentalDbContext>(
            //    o => o.UseInMemoryDatabase("PlaceRentalDb"));

            var connectionString = configuration
                .GetConnectionString("PlaceRentalCs");

            services.AddDbContext<PlaceRentalDbContext>(
                o => o.UseSqlServer(connectionString));

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IPlaceRepository, PlaceRepository>();

            return services;
        }

        public static IServiceCollection AddBus(this IServiceCollection services)
        {
            services.AddScoped<IBusService, RabbitMqBusService>();

            return services;
        }

        public static IServiceCollection AddConsulConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(consulConfig =>
            {
                var address = configuration.GetSection("Consul:Host").Value;
                consulConfig.Address = new Uri(address);
            }));

            services.AddHttpClient<IUserIntegrationService, UserIntegrationService>();

            return services;
        }

        public static IServiceCollection AddIntegrationServices(this IServiceCollection services)
        {
            services.AddScoped<IUserIntegrationService, UserIntegrationService>();

            return services;
        }

        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app)
        {
            app
                .UseConsul();

            return app;
        }
        private static IApplicationBuilder UseConsul(this IApplicationBuilder app)
        {
            var consulClient = app.ApplicationServices.GetRequiredService<IConsulClient>();
            var logger = app.ApplicationServices.GetRequiredService<ILoggerFactory>().CreateLogger("Extensions");
            var lifetime = app.ApplicationServices.GetRequiredService<IHostApplicationLifetime>();

            var serviceId = Guid.NewGuid();
            var registration = new AgentServiceRegistration()
            {
                ID = $"places-service-{serviceId}",
                Name = "Places",
                Address = "localhost",
                Port = 7224
            };

            logger.LogInformation("Registering with Consul");
            consulClient.Agent.ServiceDeregister(registration.ID).ConfigureAwait(true);
            consulClient.Agent.ServiceRegister(registration).ConfigureAwait(true);

            lifetime.ApplicationStopping.Register(() =>
            {
                logger.LogInformation("Unregistering from Consul");
                consulClient.Agent.ServiceDeregister(registration.ID).ConfigureAwait(true);
            });

            return app;
        }
    }
}