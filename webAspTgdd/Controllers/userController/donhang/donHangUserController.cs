using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.donhang;

namespace webAspTgdd.Controllers.userController
{
    public class donHangUserController : Controller
    {
        private readonly donHangDBHandle dbDonHang;
        private readonly IMemoryCache cache;

        public donHangUserController(IConfiguration configuration, IMemoryCache cache)
        {
            dbDonHang = new donHangDBHandle(configuration);
            this.cache = cache;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) 
                return RedirectToAction("DangNhap", "taiKhoanUser");

            var danhSach = dbDonHang.GetDonHangByUser(maUser.Value);
            return View("donHangUser", danhSach);
        }

        [HttpPost]
        public IActionResult HuyDonHang(int id)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) 
                return Json(new { success = false });

            bool ketQua = dbDonHang.HuyDonHang(id, maUser.Value);
            if (ketQua)
            {
                cache.Remove("cache_danh_sach_san_pham");
            }
            
            return Json(new { success = ketQua });
        }
    }
}