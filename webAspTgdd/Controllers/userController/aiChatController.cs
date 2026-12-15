using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.donhang;
using webAspTgdd.Models.sanpham;

namespace webAspTgdd.Controllers.userController
{
    public class AiChatRequest
    {
        public string Message { get; set; } = "";
        public string Mode { get; set; } = "sanpham"; // "sanpham" | "tudo"
        public string? ImageBase64 { get; set; }
        public List<string>? ImagesBase64 { get; set; }
    }

    [Route("api/ai-chat")]
    [ApiController]
    public class aiChatController : ControllerBase
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly sanPhamDBHandle dbSanPham;
        private readonly donHangDBHandle dbDonHang;
        private readonly IMemoryCache cache;
        private readonly string groqApiKey;

        public aiChatController(IHttpClientFactory httpClientFactory, IConfiguration configuration, IMemoryCache cache)
        {
            this.httpClientFactory = httpClientFactory;
            this.dbSanPham = new sanPhamDBHandle(configuration);
            this.dbDonHang = new donHangDBHandle(configuration);
            this.cache = cache;
            this.groqApiKey = configuration["Groq:ApiKey"]
                ?? Environment.GetEnvironmentVariable("GROQ_API_KEY")
                ?? "";
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AiChatRequest req)
        {
            var images = new List<string>();
            if (req?.ImagesBase64 != null)
                images.AddRange(req.ImagesBase64.Where(x => !string.IsNullOrWhiteSpace(x)).Take(5));
            else if (!string.IsNullOrWhiteSpace(req?.ImageBase64))
                images.Add(req.ImageBase64);

            if (req == null || (string.IsNullOrWhiteSpace(req.Message) && images.Count == 0))
                return BadRequest(new { success = false, reply = "Vui lòng nhập câu hỏi hoặc chọn ảnh!" });

            string shopInfo = "THÔNG TIN CỬA HÀNG TECHSTORE:\n" +
                "- Tên: TechStore - Chi nhánh chính (Hệ thống bán lẻ công nghệ hàng đầu)\n" +
                "- Địa chỉ: Số nhà 34, Đường Bạch Đằng, Phường Chu Văn An, TP. Hải Phòng\n" +
                "- Hotline (8:00 - 22:00 hàng ngày): 1900 1234\n" +
                "- Email hỗ trợ: support@techstore.vn\n" +
                "- Trang Liên hệ: /lien-he | Chat trực tiếp nhân viên: /chat | Theo dõi đơn hàng: /don-hang\n" +
                "- Phí vận chuyển: 40.000đ toàn quốc. Thanh toán: COD hoặc Chuyển khoản ngân hàng.\n";

            string formatRules = "QUY TẮC TRÌNH BÀY BẮT BUỘC:\n" +
                "- TUYỆT ĐỐI KHÔNG vẽ bảng kẻ sọc (không dùng ký tự | và ---).\n" +
                "- KHÔNG dùng ký hiệu markdown như **, *, ###, ```.\n" +
                "- Trình bày bằng văn bản tiếng Việt tự nhiên, xuống dòng rõ ràng, dùng gạch đầu dòng (-) gọn đẹp như ChatGPT.\n";

            string systemPrompt;
            if (string.Equals(req.Mode, "tudo", StringComparison.OrdinalIgnoreCase))
            {
                systemPrompt = "Bạn là Trợ lý ảo AI thông minh của TechStore. Hãy trả lời mọi câu hỏi (toán học, kiến thức, đời sống, công nghệ...) bằng tiếng Việt tự nhiên, ngắn gọn, dễ hiểu.\n" +
                    "Nếu người dùng hỏi về cửa hàng TechStore, hãy trả lời chính xác theo thông tin sau:\n" +
                    shopInfo + "\n" + formatRules;
            }
            else
            {
                var products = cache.GetOrCreate("cache_danh_sach_san_pham", entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                    return dbSanPham.GetSanPham();
                }) ?? new List<sanPhamModel>();

                var sb = new StringBuilder();
                sb.AppendLine("Bạn là Trợ lý tư vấn bán hàng AI chuyên nghiệp của cửa hàng công nghệ TechStore — nói chuyện tự nhiên, thân thiện như nhân viên tư vấn thực thụ.");
                sb.AppendLine();
                sb.AppendLine(shopInfo);
                sb.AppendLine("CHÍNH SÁCH MUA HÀNG & ĐƠN HÀNG:");
                sb.AppendLine("- Cách đặt hàng: Chọn sản phẩm → bấm Thêm vào giỏ hoặc Mua ngay → điền thông tin & chọn Tỉnh/Phường → Đặt hàng.");
                sb.AppendLine("- Trạng thái đơn: Chờ xác nhận → Đang đóng hàng → Đang giao hàng → Giao thành công. Hủy đơn được khi đang Chờ xác nhận tại /don-hang.");
                sb.AppendLine();
                sb.AppendLine("DANH SÁCH SẢN PHẨM THẬT TRONG KHO (SQL):");
                foreach (var sp in products.Take(50))
                {
                    string hotTag = sp.LaHot ? " [HOT]" : "";
                    string trangThaiKho = sp.SoLuong > 0 ? $"Còn {sp.SoLuong} sp" : "Hết hàng";
                    sb.AppendLine($"- {sp.TenSanPham} ({sp.TenNhom}) - Giá: {sp.DonGia:N0}đ - {trangThaiKho}{hotTag} - Link: /chi-tiet-san-pham/{sp.MaSanPham}");
                }
                sb.AppendLine();
                var maUser = HttpContext.Session.GetInt32("MaUser");
                if (maUser.HasValue)
                {
                    var donHangs = dbDonHang.GetDonHangByUser(maUser.Value).Take(10).ToList();
                    sb.AppendLine("ĐƠN HÀNG CỦA KHÁCH HÀNG ĐANG ĐĂNG NHẬP (Dữ liệu thật từ SQL):");
                    if (donHangs.Count == 0)
                    {
                        sb.AppendLine("- Khách hàng này chưa có đơn hàng nào.");
                    }
                    else
                    {
                        foreach (var dh in donHangs)
                        {
                            string tt = dh.TrangThai switch
                            {
                                "cho_xac_nhan" => "Chờ xác nhận",
                                "dang_dong_hang" => "Đang đóng hàng",
                                "dang_giao" => "Đang giao hàng",
                                "da_giao" => "Giao thành công",
                                _ => dh.TrangThai
                            };
                            var chiTiet = dbDonHang.GetDonHangById(dh.MaDonHang)?.ChiTiet ?? new List<chiTietDonHangModel>();
                            string spList = chiTiet.Count > 0
                                ? string.Join(", ", chiTiet.Select(c => $"{c.TenSanPham} (x{c.SoLuong})"))
                                : "Không có chi tiết SP";
                            sb.AppendLine($"- Mã đơn #{dh.MaDonHang} | Ngày đặt: {dh.NgayDat:dd/MM/yyyy HH:mm} | Trạng thái: {tt} | Tổng tiền: {dh.TongThanhToan:N0}đ | Sản phẩm: {spList}");
                        }
                    }
                }
                else
                {
                    sb.AppendLine("ĐƠN HÀNG CỦA KHÁCH: Khách chưa đăng nhập (nếu khách hỏi đơn hàng của mình, hãy nhắc khách đăng nhập tại /dang-nhap).");
                }
                sb.AppendLine();
                sb.AppendLine("HƯỚNG DẪN TƯ VẤN:");
                sb.AppendLine("- Tư vấn linh hoạt theo tầm giá, nhu cầu, so sánh các mẫu có trong kho. Chỉ gợi ý đúng sản phẩm có trong danh sách SQL trên, không bịa sản phẩm.");
                sb.AppendLine("- KHI KHÁCH GỬI ẢNH: Bắt buộc nhận diện tên sản phẩm trong ảnh, đối chiếu NGAY với DANH SÁCH SẢN PHẨM THẬT TRONG KHO (SQL) ở trên và trả lời ngay lập tức: shop có sẵn mẫu đó (hoặc mẫu tương tự) hay không, kèm đầy đủ Tên sản phẩm, Giá bán, Số lượng còn lại và Link (/chi-tiet-san-pham/ID). Tuyệt đối không hỏi ngược lại chung chung khi đã nhận diện được sản phẩm.");
                sb.AppendLine("- Khi liệt kê sản phẩm, viết mỗi sản phẩm thành 1 dòng gọn đẹp: '- Tên sản phẩm: Giá - Tình trạng (/chi-tiet-san-pham/ID)'.");
                sb.AppendLine();
                sb.AppendLine(formatRules);

                systemPrompt = sb.ToString();
            }

            bool hasImage = images.Count > 0;
            string[] groqModels = hasImage
                ? new[] { "qwen/qwen3.8-27b" }
                : new[] { "openai/gpt-oss-20b", "openai/gpt-oss-120b", "qwen/qwen3.8-27b" };

            string userText = string.IsNullOrWhiteSpace(req.Message)
                ? (string.Equals(req.Mode, "tudo", StringComparison.OrdinalIgnoreCase)
                    ? "Hãy mô tả và phân tích chi tiết nội dung trong các hình ảnh này giúp mình."
                    : "Hãy nhận diện các sản phẩm trong ảnh và gợi ý các mẫu giống hoặc tương tự hiện có tại TechStore kèm giá bán.")
                : req.Message.Trim();

            object userMessageContent;
            if (hasImage)
            {
                var parts = new List<object> { new { type = "text", text = userText } };
                foreach (var img in images)
                {
                    parts.Add(new { type = "image_url", image_url = new { url = img } });
                }
                userMessageContent = parts;
            }
            else
            {
                userMessageContent = userText;
            }

            try
            {
                var client = httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", groqApiKey);

                foreach (var modelName in groqModels)
                {
                    var payload = new
                    {
                        model = modelName,
                        temperature = 0.4,
                        max_tokens = 1200,
                        messages = new object[]
                        {
                            new { role = "system", content = systemPrompt },
                            new { role = "user", content = userMessageContent }
                        }
                    };

                    var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
                    if (!response.IsSuccessStatusCode) continue;

                    var body = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(body);
                    var reply = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    if (!string.IsNullOrWhiteSpace(reply))
                    {
                        reply = LamSachVanBan(reply);
                        return Ok(new { success = true, reply });
                    }
                }

                return Ok(new { success = false, reply = "Trợ lý AI đang bận, bạn vui lòng thử lại sau giây lát nhé!" });
            }
            catch
            {
                return Ok(new { success = false, reply = "Không thể kết nối tới máy chủ AI. Vui lòng thử lại!" });
            }
        }

        private static string LamSachVanBan(string text)
        {
            text = text.Replace("**", "").Replace("###", "").Replace("##", "").Replace("`", "");
            var lines = text.Split('\n');
            var cleaned = new List<string>();
            foreach (var line in lines)
            {
                var s = line.Trim();
                if (s.StartsWith("|") && s.EndsWith("|"))
                {
                    var parts = s.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList();
                    if (parts.All(p => p.Replace("-", "").Replace(":", "").Length == 0)) continue;
                    cleaned.Add("- " + string.Join(" • ", parts));
                }
                else
                {
                    cleaned.Add(line);
                }
            }
            return string.Join("\n", cleaned).Trim();
        }
    }
}
