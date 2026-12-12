using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using webAspTgdd.Models;
using webAspTgdd.Models.lienhe;
using System;
using System.Collections.Generic;
using System.IO;

namespace webAspTgdd.Controllers.adminController
{
    public class chatAdminController : Controller
    {
        private readonly chatDBHandle dbChat;
        private readonly taiKhoanUserDBHandle dbUser;
        private readonly IWebHostEnvironment env;

        public chatAdminController(IConfiguration configuration, IWebHostEnvironment env)
        {
            dbChat = new chatDBHandle(configuration);
            dbUser = new taiKhoanUserDBHandle(configuration);
            this.env = env;
        }

        [HttpGet]
        public IActionResult Index(int? maUser)
        {
            ViewBag.DanhSachPhong = dbChat.GetAllPhong();
            ViewBag.MaUserSelected = maUser;

            if (maUser.HasValue)
            {
                ViewBag.UserSelected = dbUser.GetById(maUser.Value);
                var tinNhan = dbChat.GetChatByUser(maUser.Value);
                return View("chatAdmin", tinNhan);
            }

            return View("chatAdmin", new List<chatModel>());
        }

        [HttpPost]
        public IActionResult Send(int maUser, string noiDung, IFormFile? fileDinhKem)
        {
            if (maUser <= 0) return Json(new { success = false });

            string? duongDanTep = null;
            string? loaiTep = null;

            if (fileDinhKem != null && fileDinhKem.Length > 0)
            {
                string ext = Path.GetExtension(fileDinhKem.FileName).ToLower();
                
                if (ext == ".mp4" || ext == ".mov" || ext == ".avi" || ext == ".mkv")
                    loaiTep = "video";
                else
                    loaiTep = "image";

                duongDanTep = LuuTepTin(fileDinhKem);
            }

            if (!string.IsNullOrEmpty(noiDung) || duongDanTep != null)
            {
                // LẤY TÊN ADMIN TỪ SESSION
                string adminName = HttpContext.Session.GetString("Admin_TenNhanVien") ?? "Admin";
                
                // TRUYỀN THÊM adminName VÀO THAM SỐ hoTen
                dbChat.SendTinNhan(maUser, noiDung ?? "", "admin", duongDanTep, loaiTep, hoTen: adminName);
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