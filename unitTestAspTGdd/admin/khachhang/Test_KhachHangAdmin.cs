
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.adminController;
using webAspTgdd.Models;
using webAspTgdd.Models.donhang;

namespace unitTestAspTGdd.khachHang
{
    [TestClass]
    [DoNotParallelize]
    public class Test_KhachHangAdmin
    {
        private taiKhoanUserDBHandle dbUser = null!;
        private donHangDBHandle dbDonHang = null!;
        private khachHangAdminController controller = null!;

        [TestInitialize]
        public void SetUp()
        {
            dbUser = new taiKhoanUserDBHandle(TestConfiguration.Configuration);
            dbDonHang = new donHangDBHandle(TestConfiguration.Configuration);
            controller = new khachHangAdminController(TestConfiguration.Configuration);
        }

        // 1. Kiểm tra hiển thị danh sách khách hàng
        [TestMethod]
        public void Test_Index_HienThiDanhSachKhachHang()
        {
            var result = controller.Index(null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("khachHangAdmin", result.ViewName);

            var danhSach = result.Model as List<taiKhoanUserModel>;

            Assert.IsNotNull(danhSach);
            Assert.AreEqual(dbUser.GetAll().Count, danhSach.Count);
        }

        // 2. Kiểm tra thông tin khách hàng: họ tên, email, SĐT, địa chỉ
        [TestMethod]
        public void Test_Index_ThongTinKhachHangDayDu()
        {
            var result = controller.Index(null) as ViewResult;
            Assert.IsNotNull(result);

            var danhSach = result.Model as List<taiKhoanUserModel>;
            Assert.IsNotNull(danhSach);

            var danhSachDB = dbUser.GetAll();

            foreach (var user in danhSach)
            {
                var userDB = danhSachDB.FirstOrDefault(x => x.MaUser == user.MaUser);

                Assert.IsNotNull(userDB);
                Assert.AreEqual(userDB.HoTen, user.HoTen);
                Assert.AreEqual(userDB.Email, user.Email);
                Assert.AreEqual(userDB.SDT, user.SDT);
                Assert.AreEqual(userDB.DiaChi, user.DiaChi);
            }
        }

        // 3. Kiểm tra lấy đơn hàng theo mã khách hàng
        [TestMethod]
        public void Test_GetDonHangsByUser_LayDungDonHang()
        {
            var danhSachUser = dbUser.GetAll();
            Assert.IsTrue(danhSachUser.Count > 0);

            var user = danhSachUser.First();

            var result = controller.GetDonHangsByUser(user.MaUser) as JsonResult;

            Assert.IsNotNull(result);

            var danhSachDonHang = result.Value as List<donHangModel>;
            Assert.IsNotNull(danhSachDonHang);

            foreach (var donHang in danhSachDonHang)
            {
                Assert.AreEqual(user.MaUser, donHang.MaUser);
            }

            var danhSachDB = dbDonHang.GetDonHangByUser(user.MaUser);
            Assert.AreEqual(danhSachDB.Count, danhSachDonHang.Count);
        }

        // 4. Kiểm tra thông tin địa chỉ và số điện thoại trong đơn hàng
        [TestMethod]
        public void Test_GetDonHangsByUser_ThongTinGiaoHangChinhXac()
        {
            var danhSachUser = dbUser.GetAll();
            Assert.IsTrue(danhSachUser.Count > 0);

            var user = danhSachUser.First();
            var danhSachDB = dbDonHang.GetDonHangByUser(user.MaUser);

            var result = controller.GetDonHangsByUser(user.MaUser) as JsonResult;
            Assert.IsNotNull(result);

            var danhSach = result.Value as List<donHangModel>;
            Assert.IsNotNull(danhSach);

            foreach (var donHang in danhSach)
            {
                var donHangDB = danhSachDB.FirstOrDefault(
                    x => x.MaDonHang == donHang.MaDonHang);

                Assert.IsNotNull(donHangDB);
                Assert.AreEqual(donHangDB.NguoiNhan, donHang.NguoiNhan);
                Assert.AreEqual(donHangDB.Email, donHang.Email);
                Assert.AreEqual(donHangDB.SoDienThoai, donHang.SoDienThoai);
                Assert.AreEqual(donHangDB.DiaChi, donHang.DiaChi);
            }
        }

        // 5. Kiểm tra khách hàng không có đơn hàng
        [TestMethod]
        public void Test_GetDonHangsByUser_KhachHangKhongCoDonHang()
        {
            var result = controller.GetDonHangsByUser(int.MaxValue) as JsonResult;

            Assert.IsNotNull(result);

            var danhSach = result.Value as List<donHangModel>;

            Assert.IsNotNull(danhSach);
            Assert.AreEqual(0, danhSach.Count);
        }
    }
}
