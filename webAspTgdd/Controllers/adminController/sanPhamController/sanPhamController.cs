using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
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

        public sanPhamController(IConfiguration configuration, IWebHostEnvironment env)
        {
            dbhandle = new sanPhamDBHandle(configuration);
            this.env = env;
        }

        [HttpGet] 
        public IActionResult Index(string? tuKhoa, int? maNhom)
        {
            ModelState.Clear();
            var danhSachNhom = dbhandle.GetDanhSachNhom();
            ViewBag.DanhSachNhom = danhSachNhom;

            var danhSachSanPham = dbhandle.GetSanPham();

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
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(int id, sanPhamModel model, IFormFile? fileAnh, string? laHot)
        {
            model.MaSanPham = id;
            model.Anh = fileAnh != null && fileAnh.Length > 0 ? LuuAnh(fileAnh) : Request.Form["AnhCu"];
            model.LaHot = (laHot == "true" || laHot == "true,false");
            dbhandle.UpdateSanPham(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            dbhandle.DeleteSanPham(id);
            return RedirectToAction("Index");
        }

        private string? LuuAnh(IFormFile? fileAnh)
        {
            if (fileAnh == null || fileAnh.Length == 0) return null;
            string tenAnh = Guid.NewGuid().ToString("N") + Path.GetExtension(fileAnh.FileName);
            string webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            string thuMuc = Path.Combine(webRoot, "images");
            Directory.CreateDirectory(thuMuc);
            string duongDan = Path.Combine(thuMuc, tenAnh);
            using (FileStream stream = new FileStream(duongDan, FileMode.Create))
            {
                fileAnh.CopyTo(stream);
            }
            return "/images/" + tenAnh;
        }
    }
}