using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;

namespace webAspTgdd.Controllers.userController
{
    public class trangChuUserController : Controller
    {
        private readonly sanPhamDBHandle dbSanPham;

        public trangChuUserController(IConfiguration configuration)
        {
            dbSanPham = new sanPhamDBHandle(configuration);
        }

        // TRANG CHỦ USER: /
        [HttpGet]
        public IActionResult Index()
        {
            var danhSachSanPham = dbSanPham.GetSanPham();
            ViewBag.DanhSachSanPham = danhSachSanPham;
            return View("trangChuUser");
        }

        // API cho phần Polling
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult DanhSachSanPham()
        {
            var danhSachSanPham = dbSanPham.GetSanPham();
            return Json(danhSachSanPham);
        }
    }
}