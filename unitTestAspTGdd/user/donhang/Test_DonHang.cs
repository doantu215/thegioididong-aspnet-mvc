
using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Models;
using webAspTgdd.Models.donhang;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.donhang
{
    [TestClass]
    [DoNotParallelize]
    public class Test_DonHang
    {
        private donHangDBHandle db = null!;
        private sanPhamDBHandle dbSanPham = null!;
        private int maDonHang;
        private int maUser = 1;
        private int maSanPham;

        [TestInitialize]
        public void SetUp()
        {
            db = new donHangDBHandle(TestConfiguration.Configuration);
            dbSanPham = new sanPhamDBHandle(TestConfiguration.Configuration);
            maDonHang = 0;

            var dbUser = new taiKhoanUserDBHandle(TestConfiguration.Configuration);
            Assert.IsNotNull(dbUser.GetById(maUser), "Tài khoản kiểm thử không tồn tại.");

            var sp = dbSanPham.GetSanPham().FirstOrDefault(x => x.MaSanPham > 0 && x.SoLuong >= 1);
            Assert.IsNotNull(sp, "Không có sản phẩm còn tồn kho.");

            maSanPham = sp.MaSanPham;
        }

        [TestCleanup]
        public void TearDown()
        {
            if (maDonHang > 0)
            {
                db.CapNhatTrangThai(maDonHang, "cho_xac_nhan");
                db.HuyDonHang(maDonHang, maUser);
                maDonHang = 0;
            }
        }

        private donHangModel TaoDonHang()
        {
            var sp = dbSanPham.GetSanPhamById(maSanPham);
            Assert.IsTrue(sp.MaSanPham > 0);

            return new donHangModel
            {
                MaUser = maUser,
                NguoiNhan = "Test Don Hang",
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
        }

        private int TaoDonHangTrongDB()
        {
            int id = db.TaoDonHang(TaoDonHang());
            Assert.IsTrue(id > 0, "Tạo đơn hàng thất bại.");
            maDonHang = id;
            return id;
        }

        // 1. Lấy danh sách đơn hàng theo người dùng
        [TestMethod]
        public void Test_GetDonHangByUser_Success()
        {
            int id = TaoDonHangTrongDB();
            var danhSach = db.GetDonHangByUser(maUser);

            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Any(x => x.MaDonHang == id));
        }

        // 2. Lấy tất cả đơn hàng
        [TestMethod]
        public void Test_GetAllDonHang_Success()
        {
            int id = TaoDonHangTrongDB();
            var danhSach = db.GetAllDonHang();

            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Any(x => x.MaDonHang == id));
        }

        // 3. Lấy đơn hàng theo mã thành công
        [TestMethod]
        public void Test_GetDonHangById_Success()
        {
            int id = TaoDonHangTrongDB();
            var donHang = db.GetDonHangById(id);

            Assert.AreEqual(id, donHang.MaDonHang);
            Assert.AreEqual(maUser, donHang.MaUser);
            Assert.AreEqual("Test Don Hang", donHang.NguoiNhan);
            Assert.AreEqual(1, donHang.ChiTiet.Count);
        }

        // 4. Lấy đơn hàng theo mã không tồn tại
        [TestMethod]
        public void Test_GetDonHangById_Fail()
        {
            var donHang = db.GetDonHangById(-999999);

            Assert.AreEqual(0, donHang.MaDonHang);
        }

        // 5. Tạo đơn hàng thành công
        [TestMethod]
        public void Test_TaoDonHang_Success()
        {
            int id = TaoDonHangTrongDB();
            var donHang = db.GetDonHangById(id);

            Assert.AreEqual(id, donHang.MaDonHang);
            Assert.AreEqual(maUser, donHang.MaUser);
            Assert.AreEqual(1, donHang.ChiTiet.Count);
        }

        // 6. Cập nhật trạng thái thành công
        [TestMethod]
        public void Test_CapNhatTrangThai_Success()
        {
            int id = TaoDonHangTrongDB();
            bool ketQua = db.CapNhatTrangThai(id, "da_xac_nhan");

            Assert.IsTrue(ketQua);
            Assert.AreEqual("da_xac_nhan", db.GetDonHangById(id).TrangThai);
        }

        // 7. Cập nhật trạng thái với mã đơn hàng không tồn tại
        [TestMethod]
        public void Test_CapNhatTrangThai_Fail()
        {
            Assert.IsFalse(db.CapNhatTrangThai(-999999, "da_xac_nhan"));
        }

        // 8. Hủy đơn hàng thành công
        [TestMethod]
        public void Test_HuyDonHang_Success()
        {
            int id = TaoDonHangTrongDB();

            Assert.IsTrue(db.HuyDonHang(id, maUser));
            Assert.AreEqual(0, db.GetDonHangById(id).MaDonHang);

            maDonHang = 0;
        }

        // 9. Hủy đơn hàng không tồn tại
        [TestMethod]
        public void Test_HuyDonHang_Fail()
        {
            Assert.IsFalse(db.HuyDonHang(-999999, maUser));
        }

        // 10. Không cho người dùng khác hủy đơn hàng
        [TestMethod]
        public void Test_HuyDonHang_SaiNguoiDung_Fail()
        {
            int id = TaoDonHangTrongDB();

            bool ketQua = db.HuyDonHang(id, maUser + 999999);

            Assert.IsFalse(ketQua);
            Assert.AreEqual(id, db.GetDonHangById(id).MaDonHang);
        }

        // 11. Không cho cập nhật trạng thái rỗng
        [TestMethod]
        public void Test_CapNhatTrangThai_Rong_Fail()
        {
            int id = TaoDonHangTrongDB();

            bool ketQua = db.CapNhatTrangThai(id, "");

            Assert.IsFalse(ketQua);
            Assert.AreEqual("cho_xac_nhan", db.GetDonHangById(id).TrangThai);
        }

        // 12. Không cho cập nhật trạng thái không hợp lệ
        [TestMethod]
        public void Test_CapNhatTrangThai_KhongHopLe_Fail()
        {
            int id = TaoDonHangTrongDB();

            bool ketQua = db.CapNhatTrangThai(id, "trang_thai_khong_hop_le");

            Assert.IsFalse(ketQua);
            Assert.AreEqual("cho_xac_nhan", db.GetDonHangById(id).TrangThai);
        }

        // 13. Không cho hủy đơn hàng hai lần
        [TestMethod]
        public void Test_HuyDonHang_HuyHaiLan_Fail()
        {
            int id = TaoDonHangTrongDB();

            Assert.IsTrue(db.HuyDonHang(id, maUser));
            maDonHang = 0;

            Assert.IsFalse(db.HuyDonHang(id, maUser));
            Assert.AreEqual(0, db.GetDonHangById(id).MaDonHang);
        }
    }
}
