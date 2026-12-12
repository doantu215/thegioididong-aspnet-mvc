using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MySqlConnector;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models;

namespace unitTestAspTGdd.taikhoan
{
    [TestClass]
    public class Test_DangKy
    {
        private taiKhoanUserController controller = null!;
        private taiKhoanUserDBHandle db = null!;
        private readonly System.Collections.Generic.List<string> tenDangNhapCanXoa = new();

        [TestInitialize]
        public void SetUp()
        {
            var configuration = TestConfiguration.Configuration;

            db = new taiKhoanUserDBHandle(configuration);
            controller = new taiKhoanUserController(configuration);
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();

            using var con = new MySqlConnection(
                TestConfiguration.Configuration["ConnectionStrings:KetNoiSQL"]);

            con.Open();

            foreach (string tenDangNhap in tenDangNhapCanXoa)
            {
                using var cmd = new MySqlCommand(
                    "DELETE FROM TaiKhoanUser WHERE TenDangNhap = @TenDangNhap",
                    con);

                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                cmd.ExecuteNonQuery();
            }

            tenDangNhapCanXoa.Clear();
        }

        // Tạo tài khoản kiểm thử
        private static taiKhoanUserModel TaoTaiKhoan()
        {
            string maNgauNhien = Guid.NewGuid().ToString("N")[..12];

            return new taiKhoanUserModel
            {
                TenDangNhap = "test_" + maNgauNhien,
                Email = "test_" + maNgauNhien + "@gmail.com",
                MatKhau = "Test@123456",
                NhapLaiMatKhau = "Test@123456",
                SDT = "0912345678",
                HoTen = "Nguyen Van A"
            };
        }

        // 1. Mở trang đăng ký
        [TestMethod]
        public void DangKy_Get_TraVeViewDangKy()
        {
            var result = controller.DangKy();

            Assert.IsInstanceOfType(result, typeof(ViewResult));

            var view = (ViewResult)result;

            Assert.AreEqual("dangky", view.ViewName);
            Assert.IsInstanceOfType(view.Model, typeof(taiKhoanUserModel));
        }

        // 2. Mật khẩu nhập lại không khớp
        [TestMethod]
        public void DangKy_MatKhauKhongKhop_BaoLoi()
        {
            var model = TaoTaiKhoan();
            model.NhapLaiMatKhau = "MatKhauKhac";

            var result = controller.DangKy(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("dangky", ((ViewResult)result).ViewName);
            Assert.AreEqual(
                "Mật khẩu nhập lại không khớp.",
                controller.ViewBag.Loi);
        }

        // 3. Email sai định dạng
        [TestMethod]
        public void DangKy_EmailSai_BaoLoi()
        {
            var model = TaoTaiKhoan();
            model.Email = "email-sai";

            var result = controller.DangKy(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Email không hợp lệ! Vui lòng nhập đúng định dạng (VD: abc@gmail.com).",
                controller.ViewBag.Loi);
        }

        // 4. Số điện thoại sai định dạng
        [TestMethod]
        public void DangKy_SoDienThoaiSai_BaoLoi()
        {
            var model = TaoTaiKhoan();
            model.SDT = "123";

            var result = controller.DangKy(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Số điện thoại không hợp lệ! Phải là 10 số và bắt đầu bằng 03, 05, 07, 08, 09.",
                controller.ViewBag.Loi);
        }

        // 5. Tên đăng nhập đã tồn tại
        [TestMethod]
        public void DangKy_TenDangNhapDaTonTai_BaoLoi()
        {
            var taiKhoanDaCo = TaoTaiKhoan();
            tenDangNhapCanXoa.Add(taiKhoanDaCo.TenDangNhap);

            Assert.IsTrue(
                db.DangKy(taiKhoanDaCo),
                "Không tạo được tài khoản dữ liệu kiểm thử.");

            var modelMoi = TaoTaiKhoan();
            modelMoi.TenDangNhap = taiKhoanDaCo.TenDangNhap;

            var result = controller.DangKy(modelMoi);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Tên đăng nhập đã tồn tại.",
                controller.ViewBag.Loi);
        }

        // 6. Email đã tồn tại
        [TestMethod]
        public void DangKy_EmailDaTonTai_BaoLoi()
        {
            var taiKhoanDaCo = TaoTaiKhoan();
            tenDangNhapCanXoa.Add(taiKhoanDaCo.TenDangNhap);

            Assert.IsTrue(
                db.DangKy(taiKhoanDaCo),
                "Không tạo được tài khoản dữ liệu kiểm thử.");

            var modelMoi = TaoTaiKhoan();
            modelMoi.Email = taiKhoanDaCo.Email;

            var result = controller.DangKy(modelMoi);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Email này đã được sử dụng. Vui lòng dùng email khác!",
                controller.ViewBag.Loi);

            Assert.IsFalse(db.KiemTraTonTai(modelMoi.TenDangNhap));
        }

        // 7. Đăng ký thành công
        [TestMethod]
        public void DangKy_DuLieuHopLe_ChuyenDenDangNhap()
        {
            var model = TaoTaiKhoan();
            tenDangNhapCanXoa.Add(model.TenDangNhap);

            var result = controller.DangKy(model);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;

            Assert.AreEqual(
                nameof(taiKhoanUserController.DangNhap),
                redirect.ActionName);

            Assert.IsTrue(
                db.KiemTraTonTai(model.TenDangNhap),
                "Tài khoản chưa được lưu vào database.");
        }

        // 8. Email để trống
        [TestMethod]
        public void DangKy_EmailTrong_DuLieuHopLe()
        {
            var model = TaoTaiKhoan();
            model.Email = "";
            tenDangNhapCanXoa.Add(model.TenDangNhap);

            var result = controller.DangKy(model);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;

            Assert.AreEqual(
                nameof(taiKhoanUserController.DangNhap),
                redirect.ActionName);

            Assert.IsTrue(
                db.KiemTraTonTai(model.TenDangNhap),
                "Tài khoản chưa được lưu vào database.");
        }
    }
}
