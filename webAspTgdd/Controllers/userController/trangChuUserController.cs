using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;

namespace webAspTgdd.Controllers.userController
{
    public class trangChuUserController : Controller
    {
        private readonly sanPhamDBHandle dbSanPham;
        private readonly IMemoryCache cache;
        private const string CacheKeySanPham = "cache_danh_sach_san_pham";

        public trangChuUserController(IConfiguration configuration, IMemoryCache cache)
        {
            dbSanPham = new sanPhamDBHandle(configuration);
            this.cache = cache;
        }

        private List<sanPhamModel> LayDanhSachSanPhamCache()
        {
            return cache.GetOrCreate(CacheKeySanPham, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return dbSanPham.GetSanPham();
            }) ?? new List<sanPhamModel>();
        }

        // TRANG CHỦ USER: /
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.DanhSachSanPham = LayDanhSachSanPhamCache();
            return View("trangChuUser");
        }

        // API cho phần Polling (bỏ MoTa để giảm 70-80% dung lượng JSON)
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult DanhSachSanPham()
        {
            var list = LayDanhSachSanPhamCache().Select(sp => new
            {
                sp.MaSanPham,
                sp.TenSanPham,
                sp.SoLuong,
                sp.DonGia,
                sp.Anh,
                sp.LaHot,
                sp.MaNhom,
                sp.TenNhom
            });
            return Json(list);
        }
    }
}