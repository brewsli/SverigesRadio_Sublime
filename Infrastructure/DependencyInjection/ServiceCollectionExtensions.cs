using Microsoft.Extensions.Options;
using SvergiesRadio_Sublime.Application.Interfaces;
using SvergiesRadio_Sublime.Application.Services;
using SvergiesRadio_Sublime.Infrastructure.Clients;
using SvergiesRadio_Sublime.Infrastructure.Config;

namespace SvergiesRadio_Sublime.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<CacheSettings>(configuration.GetSection("CacheSettings"));
            services.Configure<SverigesRadioApiConfig>(configuration.GetSection("SverigesRadioApiConfig"));

            services.AddHttpClient<ISverigesRadioClient, SverigesRadioClient>((serviceProvider, client) =>
            {
                var config = serviceProvider.GetRequiredService<IOptions<SverigesRadioApiConfig>>().Value;

                client.BaseAddress = new Uri(config.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(config.TimeOutSeconds);
            });

            services.AddTransient<IProgramService, ProgramService>();

            return services;
        }
    }
}
