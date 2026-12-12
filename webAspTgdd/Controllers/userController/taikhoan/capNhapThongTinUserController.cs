using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models;
using webAspTgdd.Helpers;

namespace webAspTgdd.Controllers.userController
{
    public class capNhapThongTinUserController : Controller
    {
        private readonly taiKhoanUserDBHandle db;

        public capNhapThongTinUserController(IConfiguration configuration)
        {
            db = new taiKhoanUserDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            var user = db.GetById(maUser.Value);
            if (user == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            return View("capNhapThongTinUser", user); 
        }

        [HttpPost]
        public IActionResult CapNhatThongTin(taiKhoanUserModel model)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            // 1. Kiểm tra định dạng Email
            if (!string.IsNullOrEmpty(model.Email) && !ValidationHelper.IsValidEmail(model.Email))
            {
                ViewBag.LoiCapNhat = "Email không hợp lệ! Vui lòng nhập đúng định dạng (VD: abc@gmail.com).";
                ViewBag.ActiveTab = "info";
                return View("capNhapThongTinUser", db.GetById(maUser.Value));
            }

            // 2. Kiểm tra Email đã tồn tại (của người khác)
            if (!string.IsNullOrEmpty(model.Email) && db.KiemTraEmailTonTai(model.Email, maUser.Value))
            {
                ViewBag.LoiCapNhat = "Email này đã được sử dụng bởi tài khoản khác!";
                ViewBag.ActiveTab = "info";
                return View("capNhapThongTinUser", db.GetById(maUser.Value));
            }

            // 3. Kiểm tra định dạng Số điện thoại
            if (!string.IsNullOrEmpty(model.SDT) && !ValidationHelper.IsValidPhone(model.SDT))
            {
                ViewBag.LoiCapNhat = "Số điện thoại không hợp lệ! Phải là 10 số và bắt đầu bằng 03, 05, 07, 08, 09.";
                ViewBag.ActiveTab = "info";
                return View("capNhapThongTinUser", db.GetById(maUser.Value));
            }

            // 4. Kiểm tra SĐT đã tồn tại (của người khác)
            if (!string.IsNullOrEmpty(model.SDT) && db.KiemTraSDTTonTai(model.SDT, maUser.Value))
            {
                ViewBag.LoiCapNhat = "Số điện thoại này đã được sử dụng bởi tài khoản khác!";
                ViewBag.ActiveTab = "info";
                return View("capNhapThongTinUser", db.GetById(maUser.Value));
            }

            model.MaUser = maUser.Value;
            var userHienTai = db.GetById(maUser.Value);

            // 5. Kiểm tra Tên đăng nhập mới (nếu có thay đổi) đã tồn tại chưa
            if (userHienTai != null && model.TenDangNhap != userHienTai.TenDangNhap)
            {
                if (db.KiemTraTonTai(model.TenDangNhap))
                {
                    ViewBag.LoiCapNhat = "Tên đăng nhập đã tồn tại.";
                    ViewBag.ActiveTab = "info";
                    return View("capNhapThongTinUser", db.GetById(maUser.Value));
                }
                HttpContext.Session.SetString("TenDangNhap", model.TenDangNhap);
            }

            db.CapNhatThongTin(model);

            ViewBag.ThongBao = "Cập nhật thành công!";
            ViewBag.ActiveTab = "info";
            
            return View("capNhapThongTinUser", db.GetById(maUser.Value));
        }

        [HttpPost]
        public IActionResult DoiMatKhau(string TenDangNhap, string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            var user = db.GetById(maUser.Value);

            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.LoiDoiMatKhau = "Mật khẩu xác nhận không khớp.";
            }
            else if (!db.DoiMatKhau(maUser.Value, matKhauCu, matKhauMoi))
            {
                ViewBag.LoiDoiMatKhau = "Mật khẩu cũ không chính xác.";
            }
            else
            {
                // Kiểm tra Tên đăng nhập mới (nếu có thay đổi) đã tồn tại chưa
                if (!string.IsNullOrEmpty(TenDangNhap) && TenDangNhap != user.TenDangNhap)
                {
                    if (db.KiemTraTonTai(TenDangNhap))
                    {
                        ViewBag.LoiDoiMatKhau = "Tên đăng nhập mới đã tồn tại.";
                        ViewBag.ActiveTab = "password";
                        return View("capNhapThongTinUser", db.GetById(maUser.Value));
                    }
                    user.TenDangNhap = TenDangNhap;
                    db.CapNhatThongTin(user); 
                    HttpContext.Session.SetString("TenDangNhap", TenDangNhap); 
                }
                ViewBag.ThongBaoDoiMatKhau = "Đổi mật khẩu thành công!";
            }

            ViewBag.ActiveTab = "password";
            return View("capNhapThongTinUser", db.GetById(maUser.Value));
        }
    }
}