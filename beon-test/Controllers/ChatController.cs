using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace beon_test.Controllers
{
    public record ChatRequest(
    string Question,
    string? Model = null,
    [Range(0.0, 2.0)] float? Temperature = null,
    [Range(1, 8192)] int? MaxTokens = null);

    public record MessageDto(
        [Required, AllowedValues("system", "user", "assistant")] string Role,
        [Required] string Content);

    public record ChatAnswer(
    string Answer,
    TimeSpan ts);

    public record TokenUsage(long? Input, long? Output, long? Total);

    public record ChatStreamChunk(string Text);

    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatClient _chatClient;
        public ChatController(IChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        private static readonly Dictionary<string, string> _entries = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Phrase1"] = "BEON.tech mission is to place the brightest tech talent in the most disruptive and innovative U.S. companies.",
            ["Phrase2"] = "BEON.tech offer IT staff augmentation services for every modern tech need, from backend and frontend to AI, machine learning, DevOps and QA.",
            ["Phrase3"] = "At BEON.tech, building software means far more than just filling roles — it's about creating strong relationships, empowering careers and helping people grow."
        };

        

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ChatRequest request)
        {
            Stopwatch sp = Stopwatch.StartNew();
           
            List<ChatMessage> messages =
        [
            new(ChatRole.System,
                $"""
                Answer using only the knowledge base below.
                If the answer is not in it, reply exactly: I don't know.

                Knowledge base:
                {string.Join("\n", _entries.Select(e => $"- {e.Key}: {e.Value}"))}
                """),
            new(ChatRole.User, request.Question)
        ];

            var response = await _chatClient.GetResponseAsync(messages, new ChatOptions { Temperature = 0 });

            return Ok(response.Text);
        }
    }
}
