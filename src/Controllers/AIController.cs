using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private const string SCHOOL_TOKEN = "vtpkFruHhz8QBWCr";
        private const string SCHOOL_URL = "https://i.hunnu.edu.cn/ai/v1/chat/completions";
        private const string SCHOOL_MODEL = "hunnu-ai";
        private const string DEEPSEEK_TOKEN = "YOUR_DEEPSEEK_API_KEY";
        private const string DEEPSEEK_URL = "https://api.deepseek.com/chat/completions";
        private const string DEEPSEEK_MODEL = "deepseek-chat";

        public AIController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }
        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            try
            {
                if (request?.Messages == null || !request.Messages.Any())
                    return BadRequest(new { error = "消息不能为空" });
                try
                {
                    var schoolResponse = await CallSchoolAI(request.Messages);
                    return Content(schoolResponse, "application/json");
                }
                catch
                {
                    var deepseekResponse = await CallDeepSeekAI(request.Messages);
                    return Content(deepseekResponse, "application/json");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "所有AI服务均不可用",
                    detail = ex.Message
                });
            }
        }
        private async Task<string> CallSchoolAI(List<ChatMessage> messages)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var aiRequest = new { model = SCHOOL_MODEL, messages = messages, stream = false };

            var req = new HttpRequestMessage(HttpMethod.Post, SCHOOL_URL);
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SCHOOL_TOKEN);
            req.Content = new StringContent(JsonSerializer.Serialize(aiRequest, jsonOptions), Encoding.UTF8, "application/json");

            var res = await _httpClient.SendAsync(req);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsStringAsync();
        }
        private async Task<string> CallDeepSeekAI(List<ChatMessage> messages)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var aiRequest = new { model = DEEPSEEK_MODEL, messages = messages, stream = false, temperature = 0.7f };

            var req = new HttpRequestMessage(HttpMethod.Post, DEEPSEEK_URL);
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", DEEPSEEK_TOKEN);
            req.Content = new StringContent(JsonSerializer.Serialize(aiRequest, jsonOptions), Encoding.UTF8, "application/json");

            var res = await _httpClient.SendAsync(req);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsStringAsync();
        }
    }

    public class ChatRequest
    {
        public List<ChatMessage> Messages { get; set; } = new();
    }

    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}