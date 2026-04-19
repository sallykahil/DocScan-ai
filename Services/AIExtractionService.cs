
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DocumentProcessor.Services
{
    public class AIExtractionService
    {
        private readonly string _apiKey;

        public AIExtractionService(IConfiguration config)
        {
            _apiKey = config["Groq:ApiKey"];
        }

        public async Task<string> ExtractAsync(string blobUrl)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            var payload = new
            {
                model = "meta-llama/llama-4-scout-17b-16e-instruct",
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = new object[]
                        {
                            new { type = "text", text = "Extract from this document: vendor name, date, total amount. Return JSON only, no extra text, like this: {\"vendor\":\"\", \"date\":\"\", \"total\":0}" },
                            new { type = "image_url", image_url = new { url = blobUrl } }
                        }
                    }
                }
            };

            var response = await client.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();
            var json = JsonSerializer.Deserialize<JsonElement>(result);
            return json.GetProperty("choices")[0]
                       .GetProperty("message")
                       .GetProperty("content")
                       .GetString();
        }
    }
}
//using Microsoft.AspNetCore.Mvc;
 //using OpenAI; 
 //using OpenAI.Chat;

//namespace DocumentProcessor.Services
//{
//    public class AIExtractionService
//    {
//        private readonly string _apiKey;

//        public AIExtractionService(IConfiguration config)
//        {
//            _apiKey = config["OpenAI:ApiKey"];
//        }

//        public async Task<string> ExtractAsync(string blobUrl)
//        {
//            var client = new ChatClient("gpt-4o", _apiKey);

//            var response = await client.CompleteChatAsync(
//                new UserChatMessage(
//                    ChatMessageContentPart.CreateTextPart(
//                        "Extract from this document: vendor name, date, total amount. " +
//                        "Return JSON only, no extra text, like this: " +
//                        "{\"vendor\":\"\", \"date\":\"\", \"total\":0}"
//                    ),
//                    ChatMessageContentPart.CreateImagePart(new Uri(blobUrl))
//                )
//            );

//            return response.Value.Content[0].Text;
//        }
//    }
//}