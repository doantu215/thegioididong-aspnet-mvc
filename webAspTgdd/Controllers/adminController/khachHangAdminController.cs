using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models;
using webAspTgdd.Models.donhang;
using System.Linq;

namespace webAspTgdd.Controllers.adminController
{
    public class khachHangAdminController : Controller
    {
        private readonly taiKhoanUserDBHandle dbUser;
        private readonly donHangDBHandle dbDonHang;

        public khachHangAdminController(IConfiguration configuration)
        {
            dbUser = new taiKhoanUserDBHandle(configuration);
            dbDonHang = new donHangDBHandle(configuration);
        }

        public IActionResult Index(string? tuKhoa)
        {
            var danhSachKhachHang = dbUser.GetAll();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim().ToLower();

                danhSachKhachHang = danhSachKhachHang.Where(kh =>
                    kh.MaUser.ToString().Contains(key) ||
                    (kh.HoTen != null && kh.HoTen.ToLower().Contains(key)) ||
                    (kh.TenDangNhap != null && kh.TenDangNhap.ToLower().Contains(key)) ||
                    (kh.SDT != null && kh.SDT.Contains(key))
                ).ToList();
            }

            ViewBag.TuKhoa = tuKhoa ?? "";
            return View("khachHangAdmin", danhSachKhachHang);
        }

        [HttpGet]
        public IActionResult GetDonHangsByUser(int maUser)
        {
            var danhSachDonHang = dbDonHang.GetDonHangByUser(maUser);
            return Json(danhSachDonHang);
        }
    }
}