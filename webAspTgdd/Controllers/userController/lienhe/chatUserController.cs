using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models;
using webAspTgdd.Models.lienhe;
using System;
using System.IO;

namespace webAspTgdd.Controllers.userController
{
    public class chatUserController : Controller
    {
        private readonly chatDBHandle dbChat;
        private readonly taiKhoanUserDBHandle dbUser; 
        private readonly IWebHostEnvironment env;

        public chatUserController(IConfiguration configuration, IWebHostEnvironment env)
        {
            dbChat = new chatDBHandle(configuration);
            dbUser = new taiKhoanUserDBHandle(configuration); 
            this.env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return RedirectToAction("DangNhap", "taiKhoanUser");

            var tinNhan = dbChat.GetChatByUser(maUser.Value);
            return View("chatUser", tinNhan);
        }

        [HttpPost]
        public IActionResult Send(string noiDung, IFormFile? fileDinhKem)
        {
            var maUser = HttpContext.Session.GetInt32("MaUser");
            if (maUser == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });

            // Lấy thông tin User để lưu vào Database
            var user = dbUser.GetById(maUser.Value);
            string hoTen = user?.HoTen ?? "";
            string email = user?.Email ?? "";
            string sdt = user?.SDT ?? "";
            string diaChi = user?.DiaChi ?? "";

            string? duongDanTep = null;
            string? loaiTep = null;

            if (fileDinhKem != null && fileDinhKem.Length > 0)
            {
                string ext = Path.GetExtension(fileDinhKem.FileName).ToLower();
                
                if (ext == ".mp4" || ext == ".mov" || ext == ".avi" || ext == ".mkv" || ext == ".wmv" || ext == ".flv")
                {
                    loaiTep = "video";
                }
                else
                {
                    loaiTep = "image";
                }

                duongDanTep = LuuTepTin(fileDinhKem);
            }

            if (!string.IsNullOrEmpty(noiDung) || duongDanTep != null)
            {
                // Truyền thông tin vào hàm lưu tin nhắn
                dbChat.SendTinNhan(maUser.Value, noiDung ?? "", "user", duongDanTep, loaiTep, hoTen, email, sdt, diaChi);
            }
            return Json(new { success = true });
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