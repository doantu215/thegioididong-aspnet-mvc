using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;
using webAspTgdd.Models.nhomsanpham;
using System.Linq;

namespace webAspTgdd.Controllers.userController
{
    public class sanPhamUserController : Controller
    {
        private readonly sanPhamDBHandle dbSanPham;
        private readonly nhomSanPhamDBHandle dbNhom;
        private readonly IMemoryCache cache;

        public sanPhamUserController(IConfiguration configuration, IMemoryCache cache)
        {
            dbSanPham = new sanPhamDBHandle(configuration);
            dbNhom = new nhomSanPhamDBHandle(configuration);
            this.cache = cache;
        }

        [HttpGet]
        public IActionResult Index(int? nhomId, string? tuKhoa, decimal? giaTu, decimal? giaDen)
        {
            var danhSachSp = cache.GetOrCreate("cache_danh_sach_san_pham", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return dbSanPham.GetSanPham();
            }) ?? new List<sanPhamModel>();

            var query = danhSachSp.AsQueryable();

            if (nhomId.HasValue && nhomId.Value > 0)
                query = query.Where(sp => sp.MaNhom == nhomId.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(sp => sp.TenSanPham.ToLower().Contains(tuKhoa.Trim().ToLower()));

            if (giaTu.HasValue)
                query = query.Where(sp => sp.DonGia >= giaTu.Value);

            if (giaDen.HasValue)
                query = query.Where(sp => sp.DonGia <= giaDen.Value);

            var products = query.OrderByDescending(sp => sp.MaSanPham).ToList();

            ViewBag.DanhSachNhom = cache.GetOrCreate("cache_danh_sach_nhom", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return dbNhom.GetNhomSanPham();
            });
            ViewBag.MaNhomHienTai = nhomId ?? 0;
            ViewBag.TuKhoa = tuKhoa ?? "";
            ViewBag.GiaTu = giaTu;
            ViewBag.GiaDen = giaDen;

            return View("sanPham", products);
        }
    }
}