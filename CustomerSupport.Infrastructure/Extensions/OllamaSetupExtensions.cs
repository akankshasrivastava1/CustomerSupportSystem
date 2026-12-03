using CustomerSupport.Application.Interfaces.Services;
using CustomerSupport.Infrastructure.Configurations;
using CustomerSupport.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CustomerSupport.Infrastructure.Extensions
{
    // This static class contains the Dependency Injection setup
    // required to communicate with our local Ollama service.
    public static class OllamaSetupExtensions
    {
        // This extension method registers the Ollama configuration
        // and the Ollama HTTP service with Dependency Injection.
        // IServiceCollection: Contains the services registered in DI.
        // IConfiguration: Provides access to appsettings.json values.
        public static IServiceCollection AddOllamaSetup(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Read Ollama settings from appsettings.json.
            services.Configure<OllamaSettings>(configuration.GetSection("Ollama"));

            // Register the Ollama service with a configured HttpClient.

            // AddHttpClient<TInterface, TImplementation>() creates
            // a configured HttpClient for the implementation class.
            // IOllamaStructuredChatService: The interface used by our Application layer.
            // OllamaStructuredChatService: The actual class that sends HTTP requests to Ollama.
            // ASP.NET Core Dependency Injection automatically
            // creates the HttpClient and passes it to the service.
            services.AddHttpClient<
                IOllamaStructuredChatService,
                OllamaStructuredChatService>((provider, client) =>
                {
                    // Get the configured Ollama settings.
                    // provider gives access to registered services.
                    OllamaSettings settings = provider
                        .GetRequiredService<IOptions<OllamaSettings>>()
                        .Value;

                    // Configure the Ollama API base address.
                    client.BaseAddress = new Uri(settings.BaseUrl);

                    // Set the maximum time allowed for an HTTP request.
                    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
                });

            // Return the service collection for further registrations.
            return services;
        }
    }
}
