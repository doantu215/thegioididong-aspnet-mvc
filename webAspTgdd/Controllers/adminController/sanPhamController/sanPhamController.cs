using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;
using System;
using System.IO;
using System.Linq;

namespace webAspTgdd.Controllers.adminController.sanPhamController
{
    public class sanPhamController : Controller
    {
        private readonly sanPhamDBHandle dbhandle;
        private readonly IWebHostEnvironment env;
        private readonly IMemoryCache cache;

        public sanPhamController(IConfiguration configuration, IWebHostEnvironment env, IMemoryCache cache)
        {
            dbhandle = new sanPhamDBHandle(configuration);
            this.env = env;
            this.cache = cache;
        }

        [HttpGet] 
        public IActionResult Index(string? tuKhoa, int? maNhom)
        {
            ModelState.Clear();
            var danhSachNhom = cache.GetOrCreate("cache_danh_sach_nhom", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return dbhandle.GetDanhSachNhom();
            });
            ViewBag.DanhSachNhom = danhSachNhom;

            var danhSachSanPham = cache.GetOrCreate("cache_danh_sach_san_pham", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return dbhandle.GetSanPham();
            }) ?? new System.Collections.Generic.List<sanPhamModel>();

            // Lọc theo tên sản phẩm
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim().ToLower();
                danhSachSanPham = danhSachSanPham.Where(sp => 
                    sp.TenSanPham != null && sp.TenSanPham.ToLower().Contains(key)
                ).ToList();
            }

            // Lọc theo nhóm sản phẩm 
            if (maNhom.HasValue && maNhom.Value > 0)
            {
                danhSachSanPham = danhSachSanPham.Where(sp => sp.MaNhom == maNhom.Value).ToList();
            }

            ViewBag.TuKhoa = tuKhoa ?? "";
            ViewBag.MaNhomHienTai = maNhom ?? 0;

            return View("sanPhamAdmin", danhSachSanPham);
        }

        [HttpPost]
        public IActionResult Create(sanPhamModel model, IFormFile? fileAnh, string? laHot)
        {
            model.Anh = LuuAnh(fileAnh);
            model.LaHot = (laHot == "true" || laHot == "true,false");
            dbhandle.AddSanPham(model);
            cache.Remove("cache_danh_sach_san_pham");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(int id, sanPhamModel model, IFormFile? fileAnh, string? laHot)
        {
            model.MaSanPham = id;
            model.Anh = fileAnh != null && fileAnh.Length > 0 ? LuuAnh(fileAnh) : null;
            model.LaHot = (laHot == "true" || laHot == "true,false");
            dbhandle.UpdateSanPham(model);

            if (cache.TryGetValue("cache_danh_sach_san_pham", out System.Collections.Generic.List<sanPhamModel>? list) && list != null)
            {
                var item = list.FirstOrDefault(x => x.MaSanPham == id);
                if (item != null)
                {
                    item.TenSanPham = model.TenSanPham;
                    item.SoLuong = model.SoLuong;
                    item.DonGia = model.DonGia;
                    if (!string.IsNullOrEmpty(model.Anh)) item.Anh = model.Anh;
                    item.MoTa = model.MoTa;
                    item.LaHot = model.LaHot;
                    item.MaNhom = model.MaNhom;
                }
            }
            else
            {
                cache.Remove("cache_danh_sach_san_pham");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, anh = model.Anh });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            dbhandle.DeleteSanPham(id);

            if (cache.TryGetValue("cache_danh_sach_san_pham", out System.Collections.Generic.List<sanPhamModel>? list) && list != null)
            {
                list.RemoveAll(x => x.MaSanPham == id);
            }
            else
            {
                cache.Remove("cache_danh_sach_san_pham");
            }

            return RedirectToAction("Index");
        }

        private string? LuuAnh(IFormFile? fileAnh)
        {
            if (fileAnh == null || fileAnh.Length == 0) return null;
            using var ms = new MemoryStream();
            fileAnh.CopyTo(ms);
            string contentType = string.IsNullOrWhiteSpace(fileAnh.ContentType) ? "image/webp" : fileAnh.ContentType;
            return $"data:{contentType};base64,{Convert.ToBase64String(ms.ToArray())}";
        }
    }
}