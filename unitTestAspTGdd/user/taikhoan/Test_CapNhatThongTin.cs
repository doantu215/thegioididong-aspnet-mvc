using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MySqlConnector;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models;

namespace unitTestAspTGdd.taikhoan
{
    [TestClass]
    public class TestCapNhatThongTin
    {
        private capNhapThongTinUserController controller = null!;
        private taiKhoanUserDBHandle db = null!;
        private int maUser;
        private string tenDangNhap = null!;
        private string email = null!;

        [TestInitialize]
        public void SetUp()
        {
            maUser = 0;

            var config = TestConfiguration.Configuration;
            db = new taiKhoanUserDBHandle(config);
            controller = new capNhapThongTinUserController(config);

            string ma = Guid.NewGuid().ToString("N")[..10];
            tenDangNhap = "test" + ma;
            email = "test" + ma + "@gmail.com";

            Assert.IsTrue(
                db.DangKy(TaoTaiKhoan()),
                "Không tạo được tài khoản kiểm thử.");

            var user = db.GetAll().Find(x => x.TenDangNhap == tenDangNhap);
            Assert.IsNotNull(user);
            maUser = user!.MaUser;

            var session = new TestSession();
            session.SetInt32("MaUser", maUser);
            session.SetString("TenDangNhap", tenDangNhap);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Session = session
                }
            };
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();

            if (maUser > 0)
            {
                using var con = new MySqlConnection(
                    TestConfiguration.Configuration[
                        "ConnectionStrings:KetNoiSQL"]);

                con.Open();

                using var cmd = new MySqlCommand(
                    "DELETE FROM TaiKhoanUser WHERE MaUser = @id",
                    con);

                cmd.Parameters.AddWithValue("@id", maUser);
                cmd.ExecuteNonQuery();
            }
        }

        // Tạo tài khoản kiểm thử
        private taiKhoanUserModel TaoTaiKhoan()
        {
            return new taiKhoanUserModel
            {
                TenDangNhap = tenDangNhap,
                Email = email,
                MatKhau = "Test@123456",
                NhapLaiMatKhau = "Test@123456",
                HoTen = "Nguyen Van A"
            };
        }

        // Tạo dữ liệu cập nhật
        private taiKhoanUserModel TaoModel()
        {
            return new taiKhoanUserModel
            {
                MaUser = maUser,
                TenDangNhap = tenDangNhap,
                Email = email,
                HoTen = "Nguyen Van B",
                DiaChi = "Hai Phong"
            };
        }

        // Session giả lập
        private sealed class TestSession : ISession
        {
            private readonly Dictionary<string, byte[]> data = new();

            public IEnumerable<string> Keys => data.Keys;
            public string Id => "test";
            public bool IsAvailable => true;

            public void Clear() => data.Clear();
            public void Remove(string key) => data.Remove(key);
            public void Set(string key, byte[] value) => data[key] = value;

            public bool TryGetValue(string key, out byte[] value)
                => data.TryGetValue(key, out value!);

            public Task LoadAsync(
                CancellationToken cancellationToken = default)
                => Task.CompletedTask;

            public Task CommitAsync(
                CancellationToken cancellationToken = default)
                => Task.CompletedTask;
        }

        // 1. Đã đăng nhập, mở trang cập nhật
        [TestMethod]
        public void Index_DaDangNhap_TraVeView()
        {
            var result = controller.Index();

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "capNhapThongTinUser",
                ((ViewResult)result).ViewName);
        }

        // 2. Chưa đăng nhập, chuyển đến trang đăng nhập
        [TestMethod]
        public void Index_ChuaDangNhap_ChuyenDenDangNhap()
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Session = new TestSession()
                }
            };

            var result = controller.Index();

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;
            Assert.AreEqual("DangNhap", redirect.ActionName);
            Assert.AreEqual("taiKhoanUser", redirect.ControllerName);
        }

        // 3. Cập nhật thông tin hợp lệ
        [TestMethod]
        public void CapNhatThongTin_DuLieuHopLe_ThanhCong()
        {
            var result = controller.CapNhatThongTin(TaoModel());

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Cập nhật thành công!",
                controller.ViewBag.ThongBao);

            var user = db.GetById(maUser);
            Assert.IsNotNull(user);
            Assert.AreEqual("Nguyen Van B", user!.HoTen);
            Assert.AreEqual("Hai Phong", user.DiaChi);
        }

        // 4. Email sai định dạng
        [TestMethod]
        public void CapNhatThongTin_EmailSai_BaoLoi()
        {
            var model = TaoModel();
            model.Email = "email-sai";

            var result = controller.CapNhatThongTin(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Email không hợp lệ! Vui lòng nhập đúng định dạng (VD: abc@gmail.com).",
                controller.ViewBag.LoiCapNhat);

            Assert.AreEqual(email, db.GetById(maUser)!.Email);
        }

        // 5. Số điện thoại sai định dạng
        [TestMethod]
        public void CapNhatThongTin_SdtSai_BaoLoi()
        {
            var model = TaoModel();
            model.SDT = "123";

            var result = controller.CapNhatThongTin(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Số điện thoại không hợp lệ! Phải là 10 số và bắt đầu bằng 03, 05, 07, 08, 09.",
                controller.ViewBag.LoiCapNhat);

            Assert.IsNull(db.GetById(maUser)!.SDT);
        }

        // 6. Chưa đăng nhập, không được cập nhật
        [TestMethod]
        public void CapNhatThongTin_ChuaDangNhap_ChuyenDenDangNhap()
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Session = new TestSession()
                }
            };

            var result = controller.CapNhatThongTin(TaoModel());

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;
            Assert.AreEqual("DangNhap", redirect.ActionName);
            Assert.AreEqual("taiKhoanUser", redirect.ControllerName);
        }

        // 7. Đổi tên đăng nhập thành công
        [TestMethod]
        public void CapNhatThongTin_DoiTenDangNhap_ThanhCong()
        {
            var model = TaoModel();
            model.TenDangNhap = "new" + Guid.NewGuid().ToString("N")[..10];

            var result = controller.CapNhatThongTin(model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(
                "Cập nhật thành công!",
                controller.ViewBag.ThongBao);

            Assert.AreEqual(
                model.TenDangNhap,
                db.GetById(maUser)!.TenDangNhap);

            Assert.AreEqual(
                model.TenDangNhap,
                controller.HttpContext.Session.GetString("TenDangNhap"));
        }
    }
}
