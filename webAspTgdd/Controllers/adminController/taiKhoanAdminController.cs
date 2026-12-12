using Microsoft.AspNetCore.Mvc;
using webAspTgdd.Models.admin;

namespace webAspTgdd.Controllers.adminController
{
    public class taiKhoanAdminController : Controller
    {
        private readonly phanQuyenDBHandle db;

        public taiKhoanAdminController(IConfiguration cfg)
        {
            db = new phanQuyenDBHandle(cfg);
        }

        [HttpGet]
        public IActionResult DangNhapAdmin()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Admin_TenDangNhap")))
                return Redirect("/admin"); 
            return View();
        }

        [HttpPost]
        public IActionResult DangNhapAdmin(string tenDangNhap, string matKhau)
        {
            var user = db.KiemTraDangNhap(tenDangNhap, matKhau);
            if (user == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }

            HttpContext.Session.SetInt32("Admin_MaNhanVien", user.MaNhanVien);
            HttpContext.Session.SetString("Admin_TenDangNhap", user.TenDangNhap);
            HttpContext.Session.SetString("Admin_TenNhanVien", user.TenNhanVien);
            HttpContext.Session.SetString("Admin_Quyen",
                user.DanhSachQuyen.Contains("full") ? "full" : string.Join(",", user.DanhSachQuyen));

            return Redirect("/admin"); 
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return Redirect("/admin/dang-nhap-admin"); 
        }

        public IActionResult Index()
        {
            var quyen = HttpContext.Session.GetString("Admin_Quyen");
            if (string.IsNullOrEmpty(quyen))
                return Redirect("/admin/dang-nhap-admin");

            if (quyen != "full")
            {
                return Redirect("/admin");
            }

            ViewBag.AllQuyen = DanhSachQuyen.AllQuyen;
            ViewBag.DanhSachNhanVien = db.LayNhanVienChuaCoTaiKhoan(); 

            return View("taiKhoanAdmin", db.LayDanhSachTaiKhoan());
        }

        [HttpPost]
        public IActionResult CapNhatQuyen(int maNhanVien, string tenDangNhap, string matKhau, List<string>? quyen)
        {
            if (HttpContext.Session.GetString("Admin_Quyen") != "full")
                return Forbid();

            bool updateInfo = db.CapNhatTaiKhoan(maNhanVien, tenDangNhap, matKhau);
            if (!updateInfo)
            {
                return RedirectToAction("Index");
            }

            var dsQuyen = (quyen ?? new List<string>())
                        .Where(q => DanhSachQuyen.AllQuyen.ContainsKey(q)).ToList();

            var dsTK = db.LayDanhSachTaiKhoan();
            var tk = dsTK.FirstOrDefault(x => x.MaNhanVien == maNhanVien);
            
            if (tk != null && tk.DanhSachQuyen.Contains("full"))
            {
                return RedirectToAction("Index");
            }

            db.CapNhatQuyen(maNhanVien, dsQuyen);

            var currentMaNV = HttpContext.Session.GetInt32("Admin_MaNhanVien");
            if (currentMaNV == maNhanVien)
            {
                HttpContext.Session.SetString("Admin_Quyen", string.Join(",", dsQuyen));
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ThemTaiKhoan(string tenDangNhap, string matKhau, int maNhanVien, List<string>? quyen)
        {
            if (HttpContext.Session.GetString("Admin_Quyen") != "full")
                return Forbid();

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                return RedirectToAction("Index");
            }

            var (ok, msg) = db.ThemTaiKhoan(tenDangNhap, matKhau, maNhanVien);
            
            if (ok)
            {
                var dsQuyen = (quyen ?? new List<string>())
                              .Where(q => DanhSachQuyen.AllQuyen.ContainsKey(q)).ToList();
                db.CapNhatQuyen(maNhanVien, dsQuyen);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult XoaTaiKhoan(int maNhanVien)
        {
            if (HttpContext.Session.GetString("Admin_Quyen") != "full")
                return Forbid();

            var dsTK = db.LayDanhSachTaiKhoan();
            var tk = dsTK.FirstOrDefault(x => x.MaNhanVien == maNhanVien);
            
            if (tk == null || tk.DanhSachQuyen?.Contains("full") == true)
            {
                return RedirectToAction("Index");
            }

            db.XoaTaiKhoan(maNhanVien);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CheckQuyen()
        {
            var maNV = HttpContext.Session.GetInt32("Admin_MaNhanVien");
            if (maNV == null) return Json(new { coThayDoi = false });

            var quyenSession = HttpContext.Session.GetString("Admin_Quyen") ?? "";
            var dsTK = db.LayDanhSachTaiKhoan();
            var tk = dsTK.FirstOrDefault(x => x.MaNhanVien == maNV);
            
            if (tk != null)
            {
                var quyenDB = tk.DanhSachQuyen.Contains("full") ? "full" : string.Join(",", tk.DanhSachQuyen);
                if (quyenSession != quyenDB)
                {
                    HttpContext.Session.SetString("Admin_Quyen", quyenDB);
                    return Json(new { coThayDoi = true });
                }
            }

            return Json(new { coThayDoi = false });
        }
    }
}