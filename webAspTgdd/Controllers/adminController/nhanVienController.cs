using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.nhanvien;
using System;
using System.IO;
using System.Linq;

namespace webAspTgdd.Controllers.adminController
{
    public class nhanVienController : Controller
    {
        private readonly nhanVienDBHandle dbhandle;
        private readonly IWebHostEnvironment env;

        public nhanVienController(IConfiguration configuration, IWebHostEnvironment env)
        {
            dbhandle = new nhanVienDBHandle(configuration);
            this.env = env;
        }

        public IActionResult Index(string? tuKhoa)
        {
            ModelState.Clear();
            var danhSach = dbhandle.GetNhanVien();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim().ToLower();
                danhSach = danhSach.Where(nv =>
                    nv.MaNhanVien.ToString().Contains(key) ||
                    (nv.TenNhanVien != null && nv.TenNhanVien.ToLower().Contains(key)) ||
                    (nv.SoDienThoai != null && nv.SoDienThoai.Contains(key))
                ).ToList();
            }

            ViewBag.TuKhoa = tuKhoa ?? "";
            return View("nhanVienAdmin", danhSach);
        }

        [HttpPost]
        public IActionResult Create(nhanVienModel model, IFormFile? fileAnh)
        {
            model.Anh = LuuAnh(fileAnh);
            dbhandle.AddNhanVien(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(int id, nhanVienModel model, IFormFile? fileAnh)
        {
            model.MaNhanVien = id;
            if (fileAnh != null && fileAnh.Length > 0)
                model.Anh = LuuAnh(fileAnh);
            else
                model.Anh = Request.Form["AnhCu"];

            dbhandle.UpdateNhanVien(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            dbhandle.DeleteNhanVien(id);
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