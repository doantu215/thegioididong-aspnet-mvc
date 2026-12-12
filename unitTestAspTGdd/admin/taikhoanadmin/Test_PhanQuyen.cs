
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Models.admin;
using System;
using System.Linq;
using System.Collections.Generic;

namespace unitTestAspTGdd
{
    [TestClass]
    public class Test_PhanQuyen
    {
        private phanQuyenDBHandle db = null!;

        [TestInitialize]
        public void Setup()
        {
            db = new phanQuyenDBHandle(TestConfiguration.Configuration);
        }

        private string TaoTen() => "MT" + Guid.NewGuid().ToString("N").Substring(0, 8);

        // Kiểm tra tên quyền
        [TestMethod]
        public void Test_GetTen()
        {
            Assert.AreEqual("Sản phẩm", DanhSachQuyen.GetTen("sanpham"));
        }

        // Kiểm tra đăng nhập
        [TestMethod]
        public void Test_DangNhap()
        {
            var tk = db.LayDanhSachTaiKhoan().First();
            Assert.IsNotNull(db.KiemTraDangNhap(tk.TenDangNhap, tk.MatKhau));
            Assert.IsNull(db.KiemTraDangNhap(tk.TenDangNhap, "SaiMatKhau"));
        }

        // Kiểm tra danh sách tài khoản
        [TestMethod]
        public void Test_LayDanhSachTaiKhoan()
        {
            Assert.IsTrue(db.LayDanhSachTaiKhoan().Count > 0);
        }

        // Kiểm tra nhân viên chưa có tài khoản
        [TestMethod]
        public void Test_LayNhanVienChuaCoTaiKhoan()
        {
            Assert.IsNotNull(db.LayNhanVienChuaCoTaiKhoan());
        }

        // Kiểm tra cập nhật quyền
        [TestMethod]
        public void Test_CapNhatQuyen()
        {
            var tk = db.LayDanhSachTaiKhoan().First();
            var quyenCu = new List<string>(tk.DanhSachQuyen);

            try
            {
                Assert.IsTrue(db.CapNhatQuyen(tk.MaNhanVien, new List<string> { "sanpham", "donhang" }));
            }
            finally
            {
                db.CapNhatQuyen(tk.MaNhanVien, quyenCu);
            }
        }

        // Kiểm tra cập nhật tài khoản
        [TestMethod]
        public void Test_CapNhatTaiKhoan()
        {
            var tk = db.LayDanhSachTaiKhoan().First();
            string tenCu = tk.TenDangNhap, matKhauCu = tk.MatKhau;

            try
            {
                Assert.IsTrue(db.CapNhatTaiKhoan(tk.MaNhanVien, TaoTen(), "MSTest@123"));
            }
            finally
            {
                db.CapNhatTaiKhoan(tk.MaNhanVien, tenCu, matKhauCu);
            }
        }

        // Kiểm tra thêm tài khoản
        [TestMethod]
        public void Test_ThemTaiKhoan()
        {
            var ds = db.LayNhanVienChuaCoTaiKhoan();
            Assert.IsTrue(ds.Count > 0);

            int maNV = ds.First().MaNhanVien;

            try
            {
                var kq = db.ThemTaiKhoan(TaoTen(), "MSTest@123", maNV);
                Assert.IsTrue(kq.ok, kq.msg);
            }
            finally
            {
                db.XoaTaiKhoan(maNV);
            }
        }

        // Kiểm tra xóa tài khoản
        [TestMethod]
        public void Test_XoaTaiKhoan()
        {
            var ds = db.LayNhanVienChuaCoTaiKhoan();
            Assert.IsTrue(ds.Count > 0);

            int maNV = ds.First().MaNhanVien;
            var them = db.ThemTaiKhoan(TaoTen(), "123456", maNV);
            Assert.IsTrue(them.ok, them.msg);

            Assert.IsTrue(db.XoaTaiKhoan(maNV));
        }
    }
}
