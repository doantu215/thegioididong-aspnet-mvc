using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.nhomsanpham;

namespace webAspTgdd.Controllers.adminController.nhomSanPhamController
{
    public class nhomSanPhamController : Controller
    {
        private readonly nhomSanPhamDBHandle dbhandle;
        private readonly IMemoryCache cache;

        public nhomSanPhamController(IConfiguration configuration, IMemoryCache cache)
        {
            dbhandle = new nhomSanPhamDBHandle(configuration);
            this.cache = cache;
        }

        public IActionResult Index()
        {
            ModelState.Clear();
            return View("nhomSanPhamAdmin", dbhandle.GetNhomSanPham());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("nhomSanPhamAdmin");
        }

        [HttpPost]
        public IActionResult Create(nhomSanPhamModel model)
        {
            if (ModelState.IsValid)
            {
                dbhandle.AddNhom(model);
                cache.Remove("cache_danh_sach_nhom");
                return RedirectToAction("Index");
            }
            return View("nhomSanPhamAdmin", model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = dbhandle.GetNhomById(id);
            if (model == null) return NotFound();
            return View("nhomSanPhamAdmin", model);
        }

        [HttpPost]
        public IActionResult Edit(int id, nhomSanPhamModel model)
        {
            if (ModelState.IsValid)
            {
                model.MaNhom = id;
                dbhandle.UpdateNhom(model);
                cache.Remove("cache_danh_sach_nhom");
                cache.Remove("cache_danh_sach_san_pham");
                return RedirectToAction("Index");
            }
            return View("nhomSanPhamAdmin", model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            dbhandle.DeleteNhom(id);
            cache.Remove("cache_danh_sach_nhom");
            cache.Remove("cache_danh_sach_san_pham");
            return RedirectToAction("Index");
        }
    }
}