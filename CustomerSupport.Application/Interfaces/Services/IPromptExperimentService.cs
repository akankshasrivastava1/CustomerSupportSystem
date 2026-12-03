using CustomerSupport.Application.DTOs.AI;
namespace CustomerSupport.Application.Interfaces.Services
{
    public interface IPromptExperimentService
    {
        Task<PromptExperimentResponseDTO> TestAsync(
            PromptExperimentRequestDTO request,
            CancellationToken cancellationToken = default);
    }
}

//this service is used to test the prompt experiment feature. It takes a PromptExperimentRequestDTO as input and returns a PromptExperimentResponseDTO as output. The service is responsible for sending the request to the OpenAI API and returning the response to the client.
