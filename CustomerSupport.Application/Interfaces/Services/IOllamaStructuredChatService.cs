using CustomerSupport.Application.DTOs.AI;
namespace CustomerSupport.Application.Interfaces.Services
{
    // Defines the structured response we request from Ollama.
    public interface IOllamaStructuredChatService
    {
        // Returns JSON text plus model and usage information.
        Task<AITextResultDTO> GenerateStructuredAsync(
            string developerInstructions,
            string userInput,
            string jsonSchema,
            CancellationToken cancellationToken = default);
    }
}

