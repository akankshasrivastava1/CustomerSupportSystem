using CustomerSupport.Application.Interfaces.Services;
using CustomerSupport.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerSupport.Application.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ITicketCategoryService, TicketCategoryService>();
            services.AddScoped<IMasterDataService, MasterDataService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITicketService, TicketService>();

            // Register the Ticket Attachment Application Service
            services.AddScoped<ITicketAttachmentService, TicketAttachmentService>();

            //Knowledge Base and FAQ Application Services
            services.AddScoped<IKnowledgeBaseService, KnowledgeBaseService>();
            services.AddScoped<IFAQService, FAQService>();

            // Application service coordinates existing ticket, category,
            // priority, and Knowledge Base services with AI generation.
            services.AddScoped<ITicketAIFeatureService, TicketAIFeatureService>();

            // The new service reuses ticket retrieval and the AI provider.
            services.AddScoped<ITicketStructuredAnalysisService, TicketStructuredAnalysisService>();

            // Use the new class when the Controller requests its interface.
            services.AddScoped<ITicketMicrosoftAIAnalysisService, TicketMicrosoftAIAnalysisService>();

            // Separate coordinator for local Ollama ticket analysis.
            services.AddScoped<IOllamaTicketAnalysisService, OllamaTicketAnalysisService>();


            return services;
        }
    }
}

