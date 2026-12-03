using CustomerSupport.Application.DTOs.AI;
namespace CustomerSupport.Application.Interfaces.Services
{
    // database-backed analysis using a local model.
    public interface IOllamaTicketAnalysisService
    {
        Task<TicketStructuredAnalysisResponseDTO> AnalyzeAsync(
            int ticketId,
            CancellationToken cancellationToken = default);
    }
}

