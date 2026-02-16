using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System;
using Azure;
using Azure.AI.OpenAI;



namespace LifeNode.Controllers
{
    public class AiBotController : Controller
    {
        private readonly IConfiguration _configuration;

        public AiBotController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] BotRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Question cannot be empty.");
            }

            string botResponse;
            try
            {
                var apiKey = _configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    return StatusCode(500, "API Key is not configured.");
                }

                var openAIClient = new OpenAIClient(apiKey);

                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "gpt-3.5-turbo",
                    Messages =
                    {
                        new ChatRequestSystemMessage("You are a helpful AI assistant for 'LifeNode' platform..."),
                        new ChatRequestUserMessage(request.Question),
                    }
                };

                Response<ChatCompletions> response = await openAIClient.GetChatCompletionsAsync(chatCompletionsOptions);
                botResponse = response.Value.Choices[0].Message.Content;
            }
            catch (RequestFailedException rfex)
            {
                botResponse = "I'm sorry, there was an issue with the AI service configuration.";
                Console.WriteLine("--- Azure Request Failed Exception ---");
                Console.WriteLine($"Status Code: {rfex.Status}");
                Console.WriteLine($"Error Code: {rfex.ErrorCode}");
                Console.WriteLine($"Message: {rfex.Message}");
            }
            catch (Exception ex)
            {
                // هذا الجزء للأخطاء العامة الأخرى
                botResponse = "I'm sorry, I'm having trouble connecting to my brain right now.";
                Console.WriteLine($"--- General Exception ---");
                Console.WriteLine(ex.ToString());
            }


            return Json(new { response = botResponse });
        }
    }

    public class BotRequest
    {
        public string Question { get; set; }
    }
}
