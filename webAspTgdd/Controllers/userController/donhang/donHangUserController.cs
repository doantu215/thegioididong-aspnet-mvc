using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.donhang;

namespace webAspTgdd.Controllers.userController
{
    public class donHangUserController : Controller
    {
        private readonly donHangDBHandle dbDonHang;

        public donHangUserController(IConfiguration configuration)
        {
            dbDonHang = new donHangDBHandle(configuration);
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
            
            return Json(new { success = ketQua });
        }
    }
}