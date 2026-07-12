using Microsoft.AspNetCore.Mvc;
using QuanLyDienMay_MVC.Services;
using System.Text.Json;

namespace QuanLyDienMay_MVC.Controllers
{
    public class ChatbotController : Controller
    {
        private readonly ChatbotService _chatbotService;

        public ChatbotController(ChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
                return Json(new { success = false, message = "Tin nhắn không được trống." });

            if (request.Message.Length > 500)
                return Json(new { success = false, message = "Tin nhắn quá dài (tối đa 500 ký tự)." });

            var history = request.History ?? new List<ChatMessage>();

            var reply = await _chatbotService.GetResponseAsync(request.Message, history);

            return Json(new { success = true, message = reply });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = "";
        public List<ChatMessage>? History { get; set; }
    }
}
