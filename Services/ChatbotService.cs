using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace QuanLyDienMay_MVC.Services
{
    public class ChatbotService
    {
        private readonly AppDbContext _db;
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;

        public ChatbotService(AppDbContext db, IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _db = db;
            _http = httpClientFactory.CreateClient();
            _apiKey = config["Gemini:ApiKey"] ?? "";
            _model = config["Gemini:Model"] ?? "gemini-flash-latest";
        }

        public async Task<string> GetResponseAsync(string userMessage, List<ChatMessage> history)
        {
            // 1. Tìm sản phẩm liên quan trong DB dựa trên từ khóa
            var keywords = ExtractKeywords(userMessage);
            var products = await SearchProductsAsync(keywords);

            // 2. Tạo system prompt với context sản phẩm thực tế
            var systemPrompt = BuildSystemPrompt(products);

            // 3. Chuẩn bị danh sách contents (history + tin nhắn mới)
            var contents = new List<object>();

            // Thêm lịch sử hội thoại (tối đa 10 tin nhắn gần nhất)
            var recentHistory = history.TakeLast(10).ToList();
            foreach (var msg in recentHistory)
            {
                contents.Add(new
                {
                    role = msg.Role,
                    parts = new[] { new { text = msg.Content } }
                });
            }

            // Thêm tin nhắn hiện tại
            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = userMessage } }
            });

            // 4. Gọi Gemini API
            var requestBody = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 1024,
                    topK = 40,
                    topP = 0.95
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);

            var response = await _http.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return "⚠️ Xin lỗi, tôi đang gặp sự cố kết nối. Vui lòng thử lại sau.";
            }

            return ParseGeminiResponse(responseBody);
        }

        // ─── Helpers ────────────────────────────────────────────────────────

        private List<string> ExtractKeywords(string message)
        {
            var categories = new[] { "tivi", "tv", "tủ lạnh", "máy giặt", "điều hòa", "điều hoà",
                "laptop", "máy tính", "điện thoại", "phone", "lò vi sóng", "máy hút bụi",
                "bình nóng lạnh", "robot", "máy pha cà phê", "loa", "tai nghe", "máy ảnh" };

            var found = new List<string>();
            var msgLower = message.ToLower();

            foreach (var cat in categories)
                if (msgLower.Contains(cat))
                    found.Add(cat);

            // Thêm các từ có ý nghĩa (loại bỏ stop words)
            var stopWords = new[] { "tôi", "muốn", "mua", "hỏi", "cho", "biết", "có", "không",
                "giá", "bao", "nhiêu", "là", "gì", "thế", "nào", "như", "và", "hoặc" };
            var words = msgLower.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 2 && !stopWords.Contains(w))
                .ToList();
            found.AddRange(words);

            return found.Distinct().ToList();
        }

        private async Task<List<ProductInfo>> SearchProductsAsync(List<string> keywords)
        {
            if (!keywords.Any())
            {
                // Trả về sản phẩm nổi bật nếu không có keyword
                return await _db.Products
                    .Where(p => p.Stock > 0)
                    .OrderByDescending(p => p.IsFeatured)
                    .ThenByDescending(p => p.Rating)
                    .Take(6)
                    .Select(p => new ProductInfo
                    {
                        Name = p.Name,
                        Category = p.Category,
                        Price = p.Price,
                        Stock = p.Stock,
                        Rating = p.Rating,
                        Description = p.Description
                    })
                    .ToListAsync();
            }

            // Tìm kiếm theo keyword
            var query = _db.Products.Where(p => p.Stock > 0);
            foreach (var kw in keywords.Take(3))
            {
                var kw1 = kw;
                query = query.Where(p =>
                    p.Name.Contains(kw1) ||
                    p.Category.Contains(kw1) ||
                    p.Description.Contains(kw1));
            }

            var results = await query
                .OrderByDescending(p => p.Rating)
                .Take(5)
                .Select(p => new ProductInfo
                {
                    Name = p.Name,
                    Category = p.Category,
                    Price = p.Price,
                    Stock = p.Stock,
                    Rating = p.Rating,
                    Description = p.Description
                })
                .ToListAsync();

            // Fallback: nếu không tìm được, tìm mở rộng hơn
            if (!results.Any() && keywords.Any())
            {
                var kw = keywords.First();
                results = await _db.Products
                    .Where(p => p.Stock > 0 && (p.Name.Contains(kw) || p.Category.Contains(kw)))
                    .OrderByDescending(p => p.Rating)
                    .Take(5)
                    .Select(p => new ProductInfo
                    {
                        Name = p.Name,
                        Category = p.Category,
                        Price = p.Price,
                        Stock = p.Stock,
                        Rating = p.Rating,
                        Description = p.Description
                    })
                    .ToListAsync();
            }

            return results;
        }

        private string BuildSystemPrompt(List<ProductInfo> products)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là trợ lý AI thông minh của cửa hàng ĐiệnMáy Pro - cửa hàng điện máy uy tín hàng đầu.");
            sb.AppendLine("Nhiệm vụ của bạn:");
            sb.AppendLine("- Tư vấn và gợi ý sản phẩm điện máy phù hợp với nhu cầu khách hàng");
            sb.AppendLine("- Trả lời câu hỏi về sản phẩm, giá cả, tình trạng hàng");
            sb.AppendLine("- Hướng dẫn cách đặt hàng, thanh toán COD, theo dõi đơn hàng");
            sb.AppendLine("- Giải đáp chính sách cửa hàng");
            sb.AppendLine("");
            sb.AppendLine("CHÍNH SÁCH CỬA HÀNG:");
            sb.AppendLine("- Thanh toán: COD (tiền mặt khi nhận hàng)");
            sb.AppendLine("- Bảo hành: 12 tháng cho tất cả sản phẩm");
            sb.AppendLine("- Đổi trả: 7 ngày nếu sản phẩm lỗi");
            sb.AppendLine("- Giao hàng: 2-5 ngày làm việc");
            sb.AppendLine("");

            if (products.Any())
            {
                sb.AppendLine("SẢN PHẨM HIỆN CÓ TRONG KHO (THÔNG TIN THỰC TẾ):");
                foreach (var p in products)
                {
                    var formatted = string.Format("{0:N0}", p.Price);
                    sb.AppendLine($"• {p.Name} | Danh mục: {p.Category} | Giá: {formatted} VNĐ | Tồn kho: {p.Stock} | Đánh giá: {p.Rating}/5 ⭐");
                    if (!string.IsNullOrEmpty(p.Description))
                        sb.AppendLine($"  Mô tả: {p.Description[..Math.Min(100, p.Description.Length)]}...");
                }
            }
            else
            {
                sb.AppendLine("Hiện tại kho hàng đang cập nhật. Hãy hỏi cụ thể tên sản phẩm để tôi kiểm tra.");
            }

            sb.AppendLine("");
            sb.AppendLine("QUY TẮC TRẢ LỜI:");
            sb.AppendLine("- Luôn trả lời bằng tiếng Việt, thân thiện và chuyên nghiệp");
            sb.AppendLine("- Chỉ tư vấn sản phẩm có trong danh sách trên (không bịa đặt)");
            sb.AppendLine("- Khi gợi ý sản phẩm, hãy đề xuất 2-3 lựa chọn cụ thể với giá");
            sb.AppendLine("- Câu trả lời ngắn gọn, súc tích (không quá 200 từ)");
            sb.AppendLine("- Dùng emoji phù hợp để tạo cảm giác thân thiện");

            return sb.ToString();
        }

        private string ParseGeminiResponse(string responseBody)
        {
            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    if (firstCandidate.TryGetProperty("content", out var content) &&
                        content.TryGetProperty("parts", out var parts) &&
                        parts.GetArrayLength() > 0)
                    {
                        return parts[0].GetProperty("text").GetString() ?? "Xin lỗi, tôi không hiểu câu hỏi này.";
                    }
                }

                return "⚠️ Xin lỗi, tôi không thể xử lý yêu cầu này. Vui lòng thử lại.";
            }
            catch
            {
                return "⚠️ Đã xảy ra lỗi. Vui lòng thử lại sau.";
            }
        }
    }

    public class ChatMessage
    {
        public string Role { get; set; } = "user"; // "user" or "model"
        public string Content { get; set; } = "";
    }

    public class ProductInfo
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; } = "";
    }
}
