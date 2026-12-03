//take input from client and send to openai api
using System.ComponentModel.DataAnnotations;
namespace CustomerSupport.Application.DTOs.AI
{
    // This DTO is accepted only by our development-time lab.
    public sealed class PromptExperimentRequestDTO
    {
        [Required, StringLength(5000, MinimumLength = 5)]
        public string DeveloperInstructions { get; set; } = "";

        [Required, StringLength(12000, MinimumLength = 1)]
        public string TicketComments { get; set; } = "";

        // Optional practice data supplied by Postman.
        [StringLength(3000)]
        public string? ReferenceText { get; set; }
    }
}

//DeveloperInstructions - 2 types of input items CreateUserMessageItem and CreateDeveloperMessageItem.
//CreateUserMessageItem -- is the user input and(what the information process)
//CreateDeveloperMessageItem --(how the information process) is the developer input. The developer input is used to provide instructions to the AI model on how to process the user input. The developer input can be used to provide context, constraints, or any other information that may help the AI model generate a better response. The developer input can also be used to provide examples of how the AI model should respond to certain types of user input.
//TicketComments - actual data what need to be processed by the AI model. The ticket comments are the user input that needs to be summarized or processed by the AI model. The ticket comments can be any text data that needs to be analyzed, summarized, or processed by the AI model.
//ReferenceText -(additional info provide) optional data that can be used to provide additional context or information to the AI model. The reference text can be any text data that may help the AI model generate a better response. The reference text can also be used to provide examples of how the AI model should respond to certain types of user input.