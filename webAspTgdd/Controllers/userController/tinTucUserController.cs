using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.tintuc;
using System.Linq;

namespace webAspTgdd.Controllers.userController
{
    public class tinTucUserController : Controller
    {
        private readonly tinTucDBHandle dbhandle;

        public tinTucUserController(IConfiguration configuration)
        {
            dbhandle = new tinTucDBHandle(configuration);
        }

        public IActionResult Index()
        {
            var danhSach = dbhandle.GetAll().Where(t => t.TrangThai == "hien_thi").ToList();
            return View("tinTuc", danhSach); 
        }

        public IActionResult ChiTiet(int id)
        {
            var tinTuc = dbhandle.GetById(id);
            if (tinTuc == null || tinTuc.TrangThai != "hien_thi") 
                return NotFound();

            return View("chiTietTinTuc", tinTuc);
        }
    }
}