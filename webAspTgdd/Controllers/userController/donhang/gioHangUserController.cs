using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using webAspTgdd.Models.sanpham;

namespace webAspTgdd.Controllers.userController
{
    public class gioHangUserController : Controller
    {
        private readonly sanPhamDBHandle db;

        public gioHangUserController(IConfiguration configuration)
        {
            db = new sanPhamDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("MaUser") == null) 
                return RedirectToAction("DangNhap", "taiKhoanUser");

            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson) 
                ? new List<sanPhamModel>() 
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();
            
            return View("gioHangUser", cart);
        }

        [HttpPost]
        public IActionResult Them(int maSanPham, int soLuong)
        {
            if (HttpContext.Session.GetInt32("MaUser") == null)
                return Json(new { success = false, requireLogin = true, message = "Vui lòng đăng nhập!" });

            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson) 
                ? new List<sanPhamModel>() 
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

            // 1. Lấy tồn kho gốc từ Database (Giống hệt bên chiTietSanPhamController)
            int tonKhoThucTe = db.GetTonKhoThucTe(maSanPham);
            
            var item = cart.FirstOrDefault(x => x.MaSanPham == maSanPham);
            int soLuongDangCoTrongGio = item != null ? item.SoLuong : 0;

            // 2. Nếu tổng số lượng vượt quá kho thì chặn lại
            if (soLuongDangCoTrongGio + soLuong > tonKhoThucTe)
            {
                return Json(new { success = false, message = $"Chỉ còn {tonKhoThucTe - soLuongDangCoTrongGio} sản phẩm trong kho!" });
            }

            var sp = db.GetSanPhamById(maSanPham);
            if (sp != null)
            {
                if (item != null) 
                {
                    item.SoLuong += soLuong;
                }
                else 
                { 
                    sp.SoLuong = soLuong; // Gán số lượng mua vào item trong giỏ
                    cart.Add(sp); 
                }

                HttpContext.Session.SetString("GioHang", JsonSerializer.Serialize(cart));
                HttpContext.Session.SetInt32("CartCount", cart.Sum(x => x.SoLuong));
            }

            // 3. Tính số lượng còn lại thực tế (Tồn kho gốc - Số cũ trong giỏ - Số vừa thêm)
            int tonKhoConLai = tonKhoThucTe - (soLuongDangCoTrongGio + soLuong);

            return Json(new { 
                success = true, 
                newCount = cart.Sum(x => x.SoLuong),
                newStock = tonKhoConLai // Gửi số này về cho View cập nhật
            });
        }

        [HttpPost]
        public IActionResult CapNhatSoLuong(int maSanPham, int soLuong)
        {
            int tonKhoThucTe = db.GetTonKhoThucTe(maSanPham);
            
            if (soLuong > tonKhoThucTe)
            {
                return Json(new { success = false, message = $"Chỉ còn {tonKhoThucTe} sản phẩm trong kho!" });
            }

            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson) 
                ? new List<sanPhamModel>() 
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

            var item = cart.FirstOrDefault(x => x.MaSanPham == maSanPham);
            if (item != null)
            {
                if (soLuong > 0) item.SoLuong = soLuong;
                else cart.Remove(item);

                HttpContext.Session.SetString("GioHang", JsonSerializer.Serialize(cart));
                HttpContext.Session.SetInt32("CartCount", cart.Sum(x => x.SoLuong));
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public IActionResult Xoa(int maSanPham)
        {
            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson) 
                ? new List<sanPhamModel>() 
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

            var itemToRemove = cart.FirstOrDefault(x => x.MaSanPham == maSanPham);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                HttpContext.Session.SetString("GioHang", JsonSerializer.Serialize(cart));
                HttpContext.Session.SetInt32("CartCount", cart.Sum(x => x.SoLuong));
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult XoaTatCa()
        {
            HttpContext.Session.Remove("GioHang");
            HttpContext.Session.SetInt32("CartCount", 0);
            return RedirectToAction("Index");
        }
    }
}