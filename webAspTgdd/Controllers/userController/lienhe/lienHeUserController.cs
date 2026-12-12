using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models;
using webAspTgdd.Models.lienhe;
using System;
using System.Collections.Generic;
using System.IO;

namespace webAspTgdd.Controllers.userController.lienhe
{
    public class lienHeUserController : Controller
    {
        private readonly lienHeDBHandle dbLienHe;
        private readonly taiKhoanUserDBHandle dbUser;
        private readonly IWebHostEnvironment env;

        public lienHeUserController(IConfiguration configuration, IWebHostEnvironment env)
        {
            dbLienHe = new lienHeDBHandle(configuration);
            dbUser = new taiKhoanUserDBHandle(configuration);
            this.env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser != null)
            {
                ViewBag.User = dbUser.GetById(maUser.Value);
            }
            return View("lienHe");
        }

        [HttpPost]
        public IActionResult GuiLienHe(lienHeModel model, List<IFormFile> fileDinhKem)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            
            if (maUser == null)
            {
                return RedirectToAction("DangNhap", "taiKhoanUser");
            }

            var user = dbUser.GetById(maUser.Value);
            if (user != null)
            {
                model.MaUser = user.MaUser;
                model.HoTen = user.HoTen;
                model.Email = user.Email;
                model.SDT = user.SDT;
                model.DiaChi = user.DiaChi;
            }

            var danhSachTep = new List<tepTinModel>();

            if (fileDinhKem != null)
            {
                foreach (var file in fileDinhKem)
                {
                    if (file.Length > 0)
                    {
                        string ext = Path.GetExtension(file.FileName).ToLower();
                        
                        // Danh sách đuôi video phổ biến
                        var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".mkv", ".webm", ".flv", ".wmv", ".3gp" };
                        // Danh sách đuôi ảnh phổ biến
                        var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg", ".heic", ".tiff" };

                        string loaiTep = "unknown";
                        if (Array.Exists(videoExtensions, e => e == ext))
                            loaiTep = "video";
                        else if (Array.Exists(imageExtensions, e => e == ext))
                            loaiTep = "image";

                        // Chỉ lưu nếu là ảnh hoặc video hợp lệ
                        if (loaiTep != "unknown")
                        {
                            danhSachTep.Add(new tepTinModel { DuongDan = LuuTepTin(file), LoaiTep = loaiTep });
                        }
                    }
                }
            }

            dbLienHe.Add(model, danhSachTep);
            return RedirectToAction("Index");
        }

        private string LuuTepTin(IFormFile file)
        {
            string tenTep = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            string webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            string thuMuc = Path.Combine(webRoot, "images");
            Directory.CreateDirectory(thuMuc);
            string duongDan = Path.Combine(thuMuc, tenTep);
            
            using (FileStream stream = new FileStream(duongDan, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return "/images/" + tenTep;
        }
    }
}