using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.sanpham;
using webAspTgdd.Models.nhomsanpham;
using System.Linq;

namespace webAspTgdd.Controllers.userController
{
    public class sanPhamUserController : Controller
    {
        private readonly sanPhamDBHandle dbSanPham;
        private readonly nhomSanPhamDBHandle dbNhom;

        public sanPhamUserController(IConfiguration configuration)
        {
            dbSanPham = new sanPhamDBHandle(configuration);
            dbNhom = new nhomSanPhamDBHandle(configuration);
        }

        [HttpGet]
        public IActionResult Index(int? nhomId, string? tuKhoa)
        {
            var query = dbSanPham.GetSanPham().AsQueryable();

            if (nhomId.HasValue && nhomId.Value > 0)
                query = query.Where(sp => sp.MaNhom == nhomId.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(sp => sp.TenSanPham.ToLower().Contains(tuKhoa.Trim().ToLower()));

            var products = query.OrderByDescending(sp => sp.MaSanPham).ToList();

            ViewBag.DanhSachNhom = dbNhom.GetNhomSanPham();
            ViewBag.MaNhomHienTai = nhomId ?? 0;
            ViewBag.TuKhoa = tuKhoa ?? "";

            return View("sanPham", products);
        }
    }
}