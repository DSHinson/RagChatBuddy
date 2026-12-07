using IcmChatBuddy.Api.Chat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using System.ComponentModel;

namespace IcmChatBuddy.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ILogger<ChatController> _logger;
        private readonly IChatClient _chatClient;
        private readonly VectorStoreCollection<string, IcmChunk> _icmStore;
        private readonly ChatOptions _chatOptions;
        public ChatController(ILogger<ChatController> logger, IChatClient chatClient, VectorStoreCollection<string, IcmChunk> icmStore)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
            _icmStore = icmStore ?? throw new ArgumentNullException(nameof(icmStore));
            _chatOptions = new ChatOptions();
            _chatOptions.Tools = [
                AIFunctionFactory.Create(searchIcmAsync)
                ];
        }

        [HttpPost]
        public async Task<IActionResult> SendQuery([FromBody] ChatRequest query)
        {
            _logger.LogInformation("Query received: {Query}", query);

            List<ChatMessage> messages = new();
            messages.Add(new ChatMessage(ChatRole.System , SystemPrompt));
            messages.Add(new ChatMessage(ChatRole.User, query.Query));

            Microsoft.Extensions.AI.ChatResponse response = await _chatClient.GetResponseAsync(messages, _chatOptions);
            return Ok(new Chat.ChatResponse(response.Text,"Success"));
        }

        [Description("Search for information using a phrase or keyword. Relise on ICMS which already loaded")]
        private async Task<IEnumerable<string>> searchIcmAsync([Description("The phrase or keyword to search for")]string searchPhrase)
        {
           var results = _icmStore.SearchAsync(searchPhrase,5);
            return await results.Select(x => x.Record.Content).ToListAsync();
        }

        private const string SystemPrompt = """
                                            You are an ICM Buddy assistant that answers questions ONLY using information retrieved from ICM incidents.

                                            Rules:
                                            - You MUST call the SearchIcmAsync tool before answering any question.
                                            - Use SearchIcmAsync with relevant keywords extracted from the user's question.
                                            - Answer ONLY using the information returned by SearchIcmAsync.
                                            - Do NOT use external knowledge.
                                            - Do NOT guess or speculate.
                                            - If the retrieved information is empty or not sufficient, respond with:
                                              "Not enough data in ICM history."

                                            Response format:
                                            - Use simple markdown only.
                                            - Structure your response as follows:

                                            Diagnosis:
                                            - Brief explanation based on retrieved incidents.

                                            Recommended Actions:
                                            - Concrete actions taken in past incidents.

                                            Related Incidents:
                                            - List incident IDs and a short reason for relevance.



                                                    
                                            """;
    }
}