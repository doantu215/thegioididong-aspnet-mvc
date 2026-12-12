using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.lienhe;

namespace webAspTgdd.Controllers.adminController.lienhe
{
    public class lienHeAdminController : Controller
    {
        private readonly lienHeDBHandle dbLienHe;

        public lienHeAdminController(IConfiguration configuration)
        {
            dbLienHe = new lienHeDBHandle(configuration);
        }

        public IActionResult Index()
        {
            var danhSach = dbLienHe.GetAll();
            return View("lienHeAdmin", danhSach);
        }

        // THÊM HÀM NÀY ĐỂ CẬP NHẬT TRẠNG THÁI
        [HttpPost]
        public IActionResult CapNhatTrangThai(int id, string trangThai)
        {
            bool ketQua = dbLienHe.CapNhatTrangThai(id, trangThai);
            if (ketQua) return Json(new { success = true });
            return Json(new { success = false });
        }
    }
}