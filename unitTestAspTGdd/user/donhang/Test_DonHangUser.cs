
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models;
using webAspTgdd.Models.donhang;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.donhang
{
    [TestClass]
    [DoNotParallelize]
    public class Test_DonHangUser
    {
        private donHangUserController controller = null!;
        private donHangDBHandle db = null!;
        private sanPhamDBHandle dbSanPham = null!;
        private TestSessionDonHang session = null!;

        private int maUser = 1;
        private int maSanPham;
        private int maDonHang;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;

            controller = new donHangUserController(config);
            db = new donHangDBHandle(config);
            dbSanPham = new sanPhamDBHandle(config);
            maDonHang = 0;

            Assert.IsNotNull(
                new taiKhoanUserDBHandle(config).GetById(maUser),
                "Tài khoản kiểm thử không tồn tại.");

            var sp = dbSanPham.GetSanPham()
                .FirstOrDefault(x => x.MaSanPham > 0 && x.SoLuong >= 1);

            Assert.IsNotNull(sp, "Không có sản phẩm còn tồn kho.");
            maSanPham = sp.MaSanPham;

            session = TestWebContextDonHang.Attach(controller, maUser);
        }

        [TestCleanup]
        public void TearDown()
        {
            if (maDonHang > 0)
            {
                db.CapNhatTrangThai(maDonHang, "cho_xac_nhan");
                db.HuyDonHang(maDonHang, maUser);
            }

            controller?.Dispose();
        }

        // Tạo đơn hàng kiểm thử
        private int TaoDonHang()
        {
            var sp = dbSanPham.GetSanPhamById(maSanPham);
            Assert.IsNotNull(sp);

            var donHang = new donHangModel
            {
                MaUser = maUser,
                NguoiNhan = "Test Don Hang User",
                Email = "test@gmail.com",
                SoDienThoai = "0912345678",
                DiaChi = "Dia chi kiem thu",
                GhiChu = "Don hang test",
                PhuongThucThanhToan = "cod",
                TongTienSanPham = sp.DonGia,
                PhiVanChuyen = 40000,
                TongThanhToan = sp.DonGia + 40000,
                TrangThai = "cho_xac_nhan",
                NgayDat = System.DateTime.Now,
                ChiTiet =
                {
                    new chiTietDonHangModel
                    {
                        MaSanPham = sp.MaSanPham,
                        TenSanPham = sp.TenSanPham,
                        Anh = sp.Anh,
                        DonGia = sp.DonGia,
                        SoLuong = 1
                    }
                }
            };

            int id = db.TaoDonHang(donHang);
            Assert.IsTrue(id > 0, "Tạo đơn hàng kiểm thử thất bại.");

            maDonHang = id;
            return id;
        }

        // 1. Chưa đăng nhập thì chuyển đến trang đăng nhập
        [TestMethod]
        public void Index_ChuaDangNhap_ChuyenDenDangNhap()
        {
            TestWebContextDonHang.Attach(controller);

            var result = controller.Index() as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("DangNhap", result.ActionName);
            Assert.AreEqual("taiKhoanUser", result.ControllerName);
        }

        // 2. Đăng nhập thì hiển thị danh sách đơn hàng của người dùng
        [TestMethod]
        public void Index_DaDangNhap_HienThiDanhSachDonHang()
        {
            int id = TaoDonHang();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("donHangUser", result.ViewName);

            var danhSach = result.Model as System.Collections.Generic.List<donHangModel>;

            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Any(x => x.MaDonHang == id));
            Assert.IsTrue(danhSach.All(x => x.MaUser == maUser));
        }

        // 3. Người dùng hủy đơn hàng của mình
        [TestMethod]
        public void HuyDonHang_DonHangCuaUser_HuyThanhCong()
        {
            int id = TaoDonHang();

            var result = controller.HuyDonHang(id) as JsonResult;

            Assert.IsNotNull(result);

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(result.Value));

            Assert.IsTrue(json.RootElement.GetProperty("success").GetBoolean());
            Assert.AreEqual(0, db.GetDonHangById(id).MaDonHang);

            maDonHang = 0;
        }

        // 4. Chưa đăng nhập thì không được hủy đơn hàng
        [TestMethod]
        public void HuyDonHang_ChuaDangNhap_TraVeThatBai()
        {
            TestWebContextDonHang.Attach(controller);

            var result = controller.HuyDonHang(1) as JsonResult;

            Assert.IsNotNull(result);

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(result.Value));

            Assert.IsFalse(json.RootElement.GetProperty("success").GetBoolean());
        }
    }
}
