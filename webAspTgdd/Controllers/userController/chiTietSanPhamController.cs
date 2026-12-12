using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace webAspTgdd.Controllers.userController
{
    public class chiTietSanPhamController : Controller
    {
        private readonly sanPhamDBHandle dbSanPham;

        public chiTietSanPhamController(IConfiguration configuration)
        {
            dbSanPham = new sanPhamDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult Index(int id)
        {
            var danhSachSanPham = dbSanPham.GetSanPham();
            var sanPham = danhSachSanPham.FirstOrDefault(sp => sp.MaSanPham == id);

            if (sanPham == null) return NotFound();

            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<sanPhamModel>()
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

            var itemTrongGio = cart.FirstOrDefault(x => x.MaSanPham == id);
            int soLuongTrongGio = itemTrongGio != null ? itemTrongGio.SoLuong : 0;

            sanPham.SoLuong = sanPham.SoLuong - soLuongTrongGio;
            if (sanPham.SoLuong < 0) sanPham.SoLuong = 0;

            ViewBag.SanPhamCungNhom = danhSachSanPham
                .Where(sp => sp.MaNhom == sanPham.MaNhom && sp.MaSanPham != sanPham.MaSanPham)
                .ToList();

            return View("chiTietSanPham", sanPham);
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetThongTinSanPham(int id)
        {
            var danhSachSanPham = dbSanPham.GetSanPham();
            var sanPham = danhSachSanPham.FirstOrDefault(sp => sp.MaSanPham == id);

            if (sanPham == null) return NotFound();

            var cartJson = HttpContext.Session.GetString("GioHang");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<sanPhamModel>()
                : JsonSerializer.Deserialize<List<sanPhamModel>>(cartJson) ?? new List<sanPhamModel>();

            var itemTrongGio = cart.FirstOrDefault(x => x.MaSanPham == id);
            int soLuongTrongGio = itemTrongGio != null ? itemTrongGio.SoLuong : 0;

            int tonKhoThucTe = sanPham.SoLuong - soLuongTrongGio;
            if (tonKhoThucTe < 0) tonKhoThucTe = 0;

            return Json(new
            {
                MaSanPham = sanPham.MaSanPham,
                DonGia = sanPham.DonGia,
                SoLuong = tonKhoThucTe
            });
        }
    }
}