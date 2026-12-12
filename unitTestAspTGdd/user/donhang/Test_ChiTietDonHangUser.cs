
using System;
using System.Linq;
using System.Collections.Generic;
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
    public class Test_ChiTietDonHangUser
    {
        private chiTietDonHangController controller = null!;
        private donHangDBHandle db = null!;
        private sanPhamDBHandle dbSanPham = null!;
        private int maUser = 1;
        private int maDonHang;
        private int maSanPham;
        private int userTaoDon;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;
            controller = new chiTietDonHangController(config);
            db = new donHangDBHandle(config);
            dbSanPham = new sanPhamDBHandle(config);
            maDonHang = 0;

            Assert.IsNotNull(new taiKhoanUserDBHandle(config).GetById(maUser),
                "Tài khoản kiểm thử không tồn tại.");

            var sp = dbSanPham.GetSanPham()
                .FirstOrDefault(x => x.MaSanPham > 0 && x.SoLuong >= 1);

            Assert.IsNotNull(sp, "Không có sản phẩm còn tồn kho.");
            maSanPham = sp.MaSanPham;
        }

        [TestCleanup]
        public void TearDown()
        {
            if (maDonHang > 0)
            {
                db.CapNhatTrangThai(maDonHang, "cho_xac_nhan");
                db.HuyDonHang(maDonHang, userTaoDon);
            }

            controller?.Dispose();
        }

        private int TaoDonHang(int userId)
        {
            var sp = dbSanPham.GetSanPhamById(maSanPham);
            Assert.IsNotNull(sp);

            var donHang = new donHangModel
            {
                MaUser = userId,
                NguoiNhan = "Test Chi Tiet",
                Email = "test@gmail.com",
                SoDienThoai = "0912345678",
                DiaChi = "Dia chi kiem thu",
                GhiChu = "Don hang test",
                PhuongThucThanhToan = "cod",
                TongTienSanPham = sp.DonGia,
                PhiVanChuyen = 40000,
                TongThanhToan = sp.DonGia + 40000,
                TrangThai = "cho_xac_nhan",
                NgayDat = DateTime.Now,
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
            userTaoDon = userId;
            return id;
        }

        // 1. Chưa đăng nhập
        [TestMethod]
        public void Index_ChuaDangNhap_ChuyenDenDangNhap()
        {
            TestWebContextDonHang.Attach(controller);

            var result = controller.Index(1) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("DangNhap", result.ActionName);
            Assert.AreEqual("taiKhoanUser", result.ControllerName);
        }

        // 2. Xem chi tiết đơn hàng của mình
        [TestMethod]
        public void Index_DonHangCuaUser_HienThiChiTiet()
        {
            int id = TaoDonHang(maUser);
            TestWebContextDonHang.Attach(controller, maUser);

            var result = controller.Index(id) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("chiTietDonHang", result.ViewName);

            var donHang = result.Model as donHangModel;
            Assert.IsNotNull(donHang);
            Assert.AreEqual(id, donHang.MaDonHang);
            Assert.AreEqual(maUser, donHang.MaUser);
            Assert.IsTrue(donHang.ChiTiet.Count > 0);
        }

        // 3. Mã đơn hàng không tồn tại
        [TestMethod]
        public void Index_MaDonHangKhongTonTai_TraVeNotFound()
        {
            TestWebContextDonHang.Attach(controller, maUser);

            var result = controller.Index(-999999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        // 4. Không được xem đơn hàng của người khác
        [TestMethod]
        public void Index_DonHangNguoiKhac_TraVeNotFound()
        {
            int userKhac = 2;

            Assert.IsNotNull(new taiKhoanUserDBHandle(TestConfiguration.Configuration)
                .GetById(userKhac), "Cần có tài khoản mã 2 để kiểm thử quyền sở hữu.");

            int id = TaoDonHang(userKhac);
            TestWebContextDonHang.Attach(controller, maUser);

            var result = controller.Index(id);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}
