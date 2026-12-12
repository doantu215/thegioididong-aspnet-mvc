using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.tintuc;
using System;
using System.IO;

namespace webAspTgdd.Controllers.adminController
{
    public class tinTucAdminController : Controller
    {
        private readonly tinTucDBHandle db;
        private readonly IWebHostEnvironment env;

        public tinTucAdminController(IConfiguration configuration, IWebHostEnvironment env)
        {
            db = new tinTucDBHandle(configuration);
            this.env = env;
        }

        public IActionResult Index()
        {
            var danhSach = db.GetAll();
            return View("tinTucAdmin", danhSach);
        }

        [HttpPost]
        public IActionResult Create(tinTucModel model, IFormFile? fileAnh)
        {
            model.Anh = LuuAnh(fileAnh);
            if (model.NgayDang == default) model.NgayDang = DateTime.Now;
            
            db.Add(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(int id, tinTucModel model, IFormFile? fileAnh)
        {
            model.MaTinTuc = id;
            model.Anh = fileAnh != null && fileAnh.Length > 0 ? LuuAnh(fileAnh) : Request.Form["AnhCu"];
            
            db.Update(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            db.Delete(id);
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