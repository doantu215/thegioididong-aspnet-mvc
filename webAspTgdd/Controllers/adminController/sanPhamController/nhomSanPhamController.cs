using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.nhomsanpham;

namespace webAspTgdd.Controllers.adminController.nhomSanPhamController
{
    public class nhomSanPhamController : Controller
    {
        private readonly nhomSanPhamDBHandle dbhandle;

        public nhomSanPhamController(IConfiguration configuration)
        {
            dbhandle = new nhomSanPhamDBHandle(configuration);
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
                return RedirectToAction("Index");
            }
            return View("nhomSanPhamAdmin", model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            dbhandle.DeleteNhom(id);
            return RedirectToAction("Index");
        }
    }
}