using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.donhang;
using System.Linq;

namespace webAspTgdd.Controllers.adminController
{
    public class donHangAdminController : Controller
    {
        private readonly donHangDBHandle dbDonHang;

        public donHangAdminController(IConfiguration configuration)
        {
            dbDonHang = new donHangDBHandle(configuration);
        }

        public IActionResult Index(string? tuKhoa)
        {
            var danhSach = dbDonHang.GetAllDonHang();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim().ToLower();

                danhSach = danhSach.Where(dh =>
                    // Tìm theo Mã đơn (nhập số hoặc #số)
                    dh.MaDonHang.ToString().Contains(key) ||
                    // Tìm theo Tên người nhận
                    (dh.NguoiNhan != null && dh.NguoiNhan.ToLower().Contains(key)) ||
                    // Tìm theo SĐT
                    (dh.SoDienThoai != null && dh.SoDienThoai.Contains(key))
                ).ToList();
            }

            ViewBag.TuKhoa = tuKhoa ?? "";
            return View("donHangAdmin", danhSach);
        }

        [HttpGet]
        public IActionResult ChiTiet(int id)
        {
            var donHang = dbDonHang.GetDonHangById(id);
            if (donHang == null || donHang.MaDonHang == 0)
                return NotFound();

            return Json(donHang);
        }

        [HttpPost]
        public IActionResult CapNhatTrangThai(int id, string trangThai)
        {
            bool ketQua = dbDonHang.CapNhatTrangThai(id, trangThai);
            if (ketQua) return Json(new { success = true });
            return Json(new { success = false });
        }
    }
}