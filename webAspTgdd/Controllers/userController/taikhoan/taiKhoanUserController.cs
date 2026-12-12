using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using webAspTgdd.Models.sanpham;
using webAspTgdd.Helpers;

namespace webAspTgdd.Controllers.userController
{
    public class taiKhoanUserController : Controller
    {
        private readonly taiKhoanUserDBHandle db;

        public taiKhoanUserController(IConfiguration configuration)
        {
            db = new taiKhoanUserDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult DangKy() => View("dangky", new taiKhoanUserModel());
        
        [HttpPost]
        public IActionResult DangKy(taiKhoanUserModel model)
        {
            if (model.MatKhau != model.NhapLaiMatKhau)
            {
                ViewBag.Loi = "Mật khẩu nhập lại không khớp.";
                return View("dangky", model);
            }

            if (!string.IsNullOrEmpty(model.Email) && !ValidationHelper.IsValidEmail(model.Email))
            {
                ViewBag.Loi = "Email không hợp lệ! Vui lòng nhập đúng định dạng (VD: abc@gmail.com).";
                return View("dangky", model);
            }

            if (!string.IsNullOrEmpty(model.Email) && db.KiemTraEmailTonTai(model.Email))
            {
                ViewBag.Loi = "Email này đã được sử dụng. Vui lòng dùng email khác!";
                return View("dangky", model);
            }

            if (!string.IsNullOrEmpty(model.SDT) && !ValidationHelper.IsValidPhone(model.SDT))
            {
                ViewBag.Loi = "Số điện thoại không hợp lệ! Phải là 10 số và bắt đầu bằng 03, 05, 07, 08, 09.";
                return View("dangky", model);
            }

            if (db.KiemTraTonTai(model.TenDangNhap))
            {
                ViewBag.Loi = "Tên đăng nhập đã tồn tại.";
                return View("dangky", model);
            }

            db.DangKy(model);
            return RedirectToAction(nameof(DangNhap));
        }

        [HttpGet]
        public IActionResult DangNhap() => View("dangnhap", new taiKhoanUserModel());

        [HttpPost]
        public IActionResult DangNhap(taiKhoanUserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TenDangNhap) || string.IsNullOrWhiteSpace(model.MatKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ Tên đăng nhập/Email và Mật khẩu.";
                return View("dangnhap", model);
            }

            var user = db.DangNhap(model.TenDangNhap, model.MatKhau);

            if (user == null)
            {
                ViewBag.Loi = "Tên đăng nhập, Email hoặc mật khẩu không đúng.";
                return View("dangnhap", model);
            }

            HttpContext.Session.SetInt32("MaUser", user.MaUser);
            HttpContext.Session.SetString("TenDangNhap", user.TenDangNhap);

            var cartJson = HttpContext.Session.GetString("GioHang");
            if (!string.IsNullOrEmpty(cartJson))
            {
                var cart = JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson);
                if (cart != null)
                {
                    HttpContext.Session.SetInt32("CartCount", cart.Sum(x => x.SoLuong));
                }
            }
            else
            {
                HttpContext.Session.SetInt32("CartCount", 0);
            }

            return RedirectToAction("Index", "trangChuUser");
        }

        [HttpPost]
        public IActionResult DangXuat()
        {
            HttpContext.Session.Remove("MaUser");
            HttpContext.Session.Remove("TenDangNhap");
            HttpContext.Session.Remove("CartCount"); 
            
            return RedirectToAction("Index", "trangChuUser");
        }
    }
}