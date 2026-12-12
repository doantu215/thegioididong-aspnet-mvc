using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.thongke;
using webAspTgdd.Models.donhang;
using webAspTgdd.Models.lienhe;

namespace webAspTgdd.Controllers.adminController
{
    public class trangChuAdminController : Controller
    {
        private readonly thongKeDBHandle dbThongKe;
        private readonly donHangDBHandle dbDonHang;
        private readonly chatDBHandle dbChat;
        private readonly lienHeDBHandle dbLienHe;

        public trangChuAdminController(IConfiguration configuration)
        {
            dbThongKe = new thongKeDBHandle(configuration);
            dbDonHang = new donHangDBHandle(configuration);
            dbChat = new chatDBHandle(configuration);
            dbLienHe = new lienHeDBHandle(configuration);
        }

        public IActionResult Index()
        {
            var adminUser = HttpContext.Session.GetString("Admin_TenDangNhap");
            if (string.IsNullOrEmpty(adminUser))
            {
                return Redirect("/admin/dang-nhap-admin"); 
            }

            // KIỂM TRA QUYỀN: Nếu không phải ROOT thì đá sang trang được phân quyền đầu tiên
            var quyen = HttpContext.Session.GetString("Admin_Quyen");
            if (quyen != "full")
            {
                if (quyen != null && quyen.Contains("donhang"))
                    return Redirect("/admin/donHangAdmin");
                else if (quyen != null && quyen.Contains("sanpham"))
                    return Redirect("/admin/sanPham");
                else if (quyen != null && quyen.Contains("tintuc"))
                    return Redirect("/admin/tinTucAdmin");
                else if (quyen != null && quyen.Contains("lienhe"))
                    return Redirect("/admin/lienHeAdmin");
                else
                    return Redirect("/admin/dang-xuat"); // Nếu không có quyền gì thì đá ra ngoài
            }

            // Nếu là ROOT (full quyền) thì mới được xem trang tổng quan
            ViewBag.TongQuan = dbThongKe.GetTongQuanThongKe();
            
            var dsDonHang = dbDonHang.GetAllDonHang().Take(5).ToList();
            var dsChat = dbChat.GetAllPhong().Take(5).ToList();
            var dsLienHe = dbLienHe.GetAll().Take(5).ToList();

            ViewBag.DanhSachDonHang = dsDonHang;
            ViewBag.DanhSachChat = dsChat;
            ViewBag.DanhSachLienHe = dsLienHe;

            return View("trangChuAdmin"); 
        }
    }
}