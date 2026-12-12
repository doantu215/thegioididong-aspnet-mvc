using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.thongke;

namespace webAspTgdd.Controllers.adminController
{
    public class thongKeAdminController : Controller
    {
        private readonly thongKeDBHandle dbThongKe;

        public thongKeAdminController(IConfiguration configuration)
        {
            dbThongKe = new thongKeDBHandle(configuration);
        }

        public IActionResult Index()
        {
            var danhSachThongKe = dbThongKe.GetThongKeSanPham();
            var tongQuan = dbThongKe.GetTongQuanThongKe();
            
            ViewBag.TongQuan = tongQuan;
            return View("thongKeAdmin", danhSachThongKe);
        }
    }
}