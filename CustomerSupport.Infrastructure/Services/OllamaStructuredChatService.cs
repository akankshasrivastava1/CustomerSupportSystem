using CustomerSupport.Application.DTOs.AI;
using CustomerSupport.Application.Exceptions;
using CustomerSupport.Application.Interfaces.Services;
using CustomerSupport.Infrastructure.Configurations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace CustomerSupport.Infrastructure.Services
{
    // Sends structured chat requests to the local Ollama API.
    public sealed class OllamaStructuredChatService : IOllamaStructuredChatService
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaSettings _settings;
        private readonly ILogger<OllamaStructuredChatService> _logger;

        // HttpClient and settings are provided through DI.
        public OllamaStructuredChatService(
            HttpClient httpClient,
            IOptions<OllamaSettings> settings,
            ILogger<OllamaStructuredChatService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<AITextResultDTO> GenerateStructuredAsync(
            string developerInstructions,
            string userInput,
            string jsonSchema,
            CancellationToken cancellationToken = default)
        {
            // Check inputs before requesting a model response.
            if (string.IsNullOrWhiteSpace(developerInstructions) ||
                string.IsNullOrWhiteSpace(userInput) ||
                string.IsNullOrWhiteSpace(jsonSchema))
            {
                throw new ApplicationValidationException(["AI instructions, input, and schema are required."]);
            }

            // Parse our trusted JSON Schema into a JSON object.
            // The API's format field expects an object, not a string.
            using JsonDocument schemaDocument = JsonDocument.Parse(jsonSchema);

            // Build the request expected by POST /api/chat.
            var request = new
            {
                model = _settings.Model,
                stream = false, // Receive one complete response.
                messages = new[]
                {
                    // Application rules are separate from ticket data.
                    new { role = "system", content = developerInstructions },
                    new { role = "user", content = userInput }
                },

                // Specify the JSON Schema that the AI response should follow.
                // This schema defines the expected JSON property names,
                // data types, required fields, and allowed values.
                // RootElement gets the JSON Schema from schemaDocument.
                // Clone() creates an independent copy of that JSON element
                format = schemaDocument.RootElement.Clone()
            };

            try
            {
                // Call Ollama on localhost through HttpClient.
                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsJsonAsync("api/chat", request, cancellationToken);

                // Check whether the HTTP request to Ollama was successful.
                // HTTP status codes from 200 to 299 indicate success.
                // Examples:
                // 200 OK - Ollama processed the request successfully.

                // HTTP status codes outside this range indicate a failure.
                // Examples:
                // 400 Bad Request - The request contains invalid information.
                // 404 Not Found - The requested API endpoint or model may not exist.
                // 500 Internal Server Error - An error occurred on the server.
                //
                // If the status code indicates success, execution continues normally.
                // If it indicates failure, this method throws an HttpRequestException.
                httpResponse.EnsureSuccessStatusCode();

                // Read the JSON response returned by Ollama.
                await using var responseStream = await httpResponse
                    .Content.ReadAsStreamAsync(cancellationToken);

                // Convert the response Stream into a JsonDocument.
                // JsonDocument allows us to read and access JSON properties
                // without creating a separate C# class for the outer response.
                using JsonDocument responseJson =
                    await JsonDocument.ParseAsync(
                        responseStream,
                        cancellationToken: cancellationToken);

                // Get the root element of the JSON response.
                // RootElement represents the main JSON value returned by Ollama.
                // For Ollama's /api/chat endpoint, the root is normally
                // a JSON object containing properties such as:
                // model, message, and other response details.
                JsonElement root = responseJson.RootElement;

                // The actual model output is inside message.content.
                if (!root.TryGetProperty("message", out var message) ||
                    !message.TryGetProperty("content", out var content))
                {
                    throw new AIException("Ollama returned an unexpected response.");
                }

                // GetString() converts the JSON string value into a C# string.
                // It may return null if the JSON value is null.
                // For our Customer Support Application, this text
                // should contain the structured JSON generated by the AI model.
                // We will later deserialize this JSON text into our
                // strongly typed TicketAnalysisDTO class.
                string? output = content.GetString();
                if (string.IsNullOrWhiteSpace(output))
                {
                    throw new AIException("Ollama returned an empty analysis.");
                }

                // Get the number of input tokens processed by the AI model
                int inputTokens = ReadCount(root, "prompt_eval_count");

                // Get the number of output tokens generated by the AI model.
                int outputTokens = ReadCount(root, "eval_count");

                _logger.LogInformation(
                    "Ollama model {Model} completed; tokens {Tokens}",
                    _settings.Model, inputTokens + outputTokens);

                // Reuse the DTO from the earlier OpenAI chapters.
                return new AITextResultDTO
                {
                    Text = output.Trim(),
                    Model = _settings.Model,
                    // Ollama does not return an OpenAI response ID.
                    ResponseId = string.Empty,
                    InputTokens = inputTokens,
                    OutputTokens = outputTokens,
                    TotalTokens = inputTokens + outputTokens
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Local Ollama API failed.");
                throw new AIException("Cannot connect to Ollama or complete the request.");
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                throw new AIException("Ollama took too long to generate a response.");
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Invalid Ollama API JSON.");
                throw new AIException("Ollama returned an invalid API response.");
            }
        }

        // Some models or versions omit token counts.
        // Return zero when the selected field is unavailable.
        private static int ReadCount(JsonElement root, string name)
        {
            return root.TryGetProperty(name, out var value) &&
                   value.TryGetInt32(out int count) ? count : 0;
        }
    }
}

