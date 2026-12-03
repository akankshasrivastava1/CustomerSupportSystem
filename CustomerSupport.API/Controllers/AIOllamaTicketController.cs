using CustomerSupport.API.Models;
using CustomerSupport.Application.DTOs.AI;
using CustomerSupport.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSupport.API.Controllers
{
    [ApiController]
    [Route("api/ai/tickets")]
    [Authorize(Roles = "Administrator,SupportExecutive")]
    public sealed class AIOllamaTicketController : ControllerBase
    {
        private readonly IOllamaTicketAnalysisService _service;

        // The service is provided by Dependency Injection.
        public AIOllamaTicketController(IOllamaTicketAnalysisService service)
        {
            _service = service;
        }

        // POST /api/ai/tickets/1001/ollama-analysis
        [HttpPost("{ticketId:int}/ollama-analysis")]
        public async Task<ActionResult<ApiResponse<TicketStructuredAnalysisResponseDTO>>> Analyze(
            int ticketId,
            CancellationToken cancellationToken)
        {
            // Loads the permitted ticket and calls the local model.
            var result = await _service.AnalyzeAsync(ticketId, cancellationToken);

            return Ok(ApiResponse<
                TicketStructuredAnalysisResponseDTO>.SuccessResponse(
                    result,
                    "Local ticket analysis generated."));
        }
    }
}
