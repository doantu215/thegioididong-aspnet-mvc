using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.donhang;

namespace webAspTgdd.Controllers.userController
{
    public class chiTietDonHangController : Controller
    {
        private readonly donHangDBHandle dbDonHang;

        public chiTietDonHangController(IConfiguration configuration)
        {
            dbDonHang = new donHangDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult Index(int id)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            var donHang = dbDonHang.GetDonHangById(id);

            if (donHang == null || donHang.MaUser != maUser.Value)
                return NotFound();

            return View("chiTietDonHang", donHang);
        }
    }
}