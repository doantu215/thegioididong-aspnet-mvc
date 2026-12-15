using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using webAspTgdd.Models.sanpham;
using webAspTgdd.Models.donhang;
using webAspTgdd.Models;
using webAspTgdd.Helpers;

namespace webAspTgdd.Controllers.userController
{
    public class thanhToanUserController : Controller
    {
        private readonly sanPhamDBHandle db;
        private readonly donHangDBHandle dbDonHang;
        private readonly taiKhoanUserDBHandle dbUser;
        private readonly IMemoryCache cache;

        public thanhToanUserController(IConfiguration configuration, IMemoryCache cache)
        {
            db = new sanPhamDBHandle(configuration);
            dbDonHang = new donHangDBHandle(configuration);
            dbUser = new taiKhoanUserDBHandle(configuration);
            this.cache = cache;
        }

        [HttpGet]
        public IActionResult Index(bool buyNow = false, int maSanPham = 0, int soLuong = 1)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null)
                return RedirectToAction("DangNhap", "taiKhoanUser");

            var user = dbUser.GetById(maUser.Value);
            ViewBag.User = user;

            var danhSach = new List<sanPhamModel>();

            if (buyNow && maSanPham > 0)
            {
                var sp = db.GetSanPhamById(maSanPham);
                if (sp == null)
                    return RedirectToAction("Index", "gioHangUser");

                sp.SoLuong = soLuong > sp.SoLuong ? sp.SoLuong : (soLuong < 1 ? 1 : soLuong);
                danhSach.Add(sp);
                ViewBag.IsBuyNow = true;
            }
            else
            {
                var cartJson = HttpContext.Session.GetString("GioHang");
                danhSach = string.IsNullOrEmpty(cartJson)
                    ? new List<sanPhamModel>()
                    : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

                if (danhSach.Count == 0)
                    return RedirectToAction("Index", "gioHangUser");

                ViewBag.IsBuyNow = false;
            }

            return View("thanhToanUser", danhSach);
        }

        [HttpPost]
        public IActionResult DatHang(
            string nguoiNhan,
            string soDienThoai,
            string diaChi,
            string? ghiChu,
            string phuongThucThanhToan,
            bool isBuyNow,
            int maSanPhamBuyNow,
            int soLuongBuyNow)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null)
                return RedirectToAction("DangNhap", "taiKhoanUser");

            // Lưu lại dữ liệu để nếu lỗi còn hiển thị lại form
            var user = dbUser.GetById(maUser.Value);
            ViewBag.User = user;
            ViewBag.IsBuyNow = isBuyNow;
            ViewBag.NguoiNhan = nguoiNhan;
            ViewBag.SoDienThoai = soDienThoai;
            ViewBag.DiaChi = diaChi;
            ViewBag.GhiChu = ghiChu;

            // 1. Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(nguoiNhan))
            {
                TempData["Loi"] = "Vui lòng nhập tên người nhận.";
                return RedirectToAction("Index", new { buyNow = isBuyNow, maSanPham = maSanPhamBuyNow, soLuong = soLuongBuyNow });
            }

            if (!ValidationHelper.IsValidPhone(soDienThoai))
            {
                TempData["Loi"] = "Số điện thoại không hợp lệ! Phải là 10 số và bắt đầu bằng 03, 05, 07, 08, 09.";
                return RedirectToAction("Index", new { buyNow = isBuyNow, maSanPham = maSanPhamBuyNow, soLuong = soLuongBuyNow });
            }

            if (string.IsNullOrWhiteSpace(diaChi))
            {
                TempData["Loi"] = "Vui lòng nhập địa chỉ.";
                return RedirectToAction("Index", new { buyNow = isBuyNow, maSanPham = maSanPhamBuyNow, soLuong = soLuongBuyNow });
            }

            // 2. Lấy danh sách sản phẩm
            var danhSachDat = new List<sanPhamModel>();

            if (isBuyNow && maSanPhamBuyNow > 0)
            {
                var sp = db.GetSanPhamById(maSanPhamBuyNow);
                if (sp == null)
                {
                    TempData["Loi"] = "Sản phẩm không tồn tại.";
                    return RedirectToAction("Index", "gioHangUser");
                }
                sp.SoLuong = soLuongBuyNow < 1 ? 1 : soLuongBuyNow;
                danhSachDat.Add(sp);
            }
            else
            {
                var cartJson = HttpContext.Session.GetString("GioHang");
                danhSachDat = string.IsNullOrEmpty(cartJson)
                    ? new List<sanPhamModel>()
                    : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

                if (danhSachDat.Count == 0)
                {
                    TempData["Loi"] = "Giỏ hàng trống.";
                    return RedirectToAction("Index", "gioHangUser");
                }
            }

            // 3. Kiểm tra tồn kho
            foreach (var item in danhSachDat)
            {
                var sp = db.GetSanPhamById(item.MaSanPham);
                if (sp == null || sp.SoLuong < item.SoLuong)
                {
                    TempData["Loi"] = $"Sản phẩm {sp?.TenSanPham ?? "không xác định"} không đủ tồn kho.";
                    return RedirectToAction("Index", new { buyNow = isBuyNow, maSanPham = maSanPhamBuyNow, soLuong = soLuongBuyNow });
                }
            }

            // 4. Tạo đơn hàng
            var donHang = new donHangModel
            {
                MaUser = maUser.Value,
                NguoiNhan = nguoiNhan.Trim(),
                Email = user?.Email ?? "",
                SoDienThoai = soDienThoai.Trim(),
                DiaChi = diaChi.Trim(),
                GhiChu = ghiChu?.Trim(),
                PhuongThucThanhToan = phuongThucThanhToan ?? "cod",
                PhiVanChuyen = 40000,
                TrangThai = "cho_xac_nhan",
                NgayDat = DateTime.Now
            };

            foreach (var item in danhSachDat)
            {
                var sp = db.GetSanPhamById(item.MaSanPham);
                if (sp == null) continue;

                donHang.ChiTiet.Add(new chiTietDonHangModel
                {
                    MaSanPham = sp.MaSanPham,
                    TenSanPham = sp.TenSanPham,
                    Anh = sp.Anh,
                    DonGia = sp.DonGia,
                    SoLuong = item.SoLuong
                });
            }

            donHang.TongTienSanPham = donHang.ChiTiet.Sum(x => x.ThanhTien);
            donHang.TongThanhToan = donHang.TongTienSanPham + donHang.PhiVanChuyen;

            int maDonHang = dbDonHang.TaoDonHang(donHang);
            if (maDonHang > 0)
            {
                cache.Remove("cache_danh_sach_san_pham");
            }

            if (maDonHang == 0)
            {
                TempData["Loi"] = "Đặt hàng thất bại. Vui lòng thử lại.";
                return RedirectToAction("Index", new { buyNow = isBuyNow, maSanPham = maSanPhamBuyNow, soLuong = soLuongBuyNow });
            }

            if (!isBuyNow)
            {
                HttpContext.Session.Remove("GioHang");
                HttpContext.Session.SetInt32("CartCount", 0);
            }

            TempData["ThongBao"] = "Đặt hàng thành công!";
            return RedirectToAction("Index", "donHangUser");
        }
    }
}