using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models;

namespace unitTestAspTGdd.taikhoan
{
    [TestClass]
    public class Test_DangNhap
    {
        private taiKhoanUserController controller = null!;

        [TestInitialize]
        public void SetUp()
        {
            controller = new taiKhoanUserController(
                TestConfiguration.Configuration);

            var context = new DefaultHttpContext
            {
                Session = new TestSession()
            };

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = context
            };
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();
        }

        // 1. Mở trang đăng nhập
        [TestMethod]
        public void DangNhap_Get_TraVeViewDangNhap()
        {
            var result = controller.DangNhap();

            Assert.IsInstanceOfType(result, typeof(ViewResult));

            var view = (ViewResult)result;

            Assert.AreEqual("dangnhap", view.ViewName);
            Assert.IsInstanceOfType(view.Model, typeof(taiKhoanUserModel));
        }

        // 2. Đăng nhập bằng tên đăng nhập
        [TestMethod]
        public void DangNhap_TenDangNhapDung_ThanhCong()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tuabc",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;

            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("trangChuUser", redirect.ControllerName);
        }

        // 3. Đăng nhập bằng Gmail
        [TestMethod]
        public void DangNhap_GmailDung_ThanhCong()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tutuoi215@gmail.com",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = (RedirectToActionResult)result;

            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("trangChuUser", redirect.ControllerName);
        }

        // 4. Tên đăng nhập để trống
        [TestMethod]
        public void DangNhap_TenDangNhapTrong_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));

            Assert.AreEqual(
                "Vui lòng nhập đầy đủ Tên đăng nhập/Email và Mật khẩu.",
                controller.ViewBag.Loi);
        }

        // 5. Mật khẩu để trống
        [TestMethod]
        public void DangNhap_MatKhauTrong_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tuabc",
                MatKhau = ""
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 6. Tên đăng nhập và mật khẩu đều trống
        [TestMethod]
        public void DangNhap_TatCaTrong_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "",
                MatKhau = ""
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 7. Tên đăng nhập không tồn tại
        [TestMethod]
        public void DangNhap_TenDangNhapKhongTonTai_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "khongtontai98765",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 8. Gmail không tồn tại
        [TestMethod]
        public void DangNhap_GmailKhongTonTai_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "khongtontai98765@gmail.com",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 9. Tên đăng nhập đúng nhưng mật khẩu sai
        [TestMethod]
        public void DangNhap_TenDungMatKhauSai_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tuabc",
                MatKhau = "sai123"
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 10. Gmail đúng nhưng mật khẩu sai
        [TestMethod]
        public void DangNhap_GmailDungMatKhauSai_BaoLoi()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tutuoi215@gmail.com",
                MatKhau = "sai123"
            });

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.IsNotNull(controller.ViewBag.Loi);
        }

        // 11. Đăng nhập thành công và lưu Session
        [TestMethod]
        public void DangNhap_ThanhCong_LuuSession()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tuabc",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            Assert.AreEqual(
                "tuabc",
                controller.HttpContext.Session.GetString("TenDangNhap"));

            Assert.IsNotNull(
                controller.HttpContext.Session.GetInt32("MaUser"));
        }

        // 12. Giỏ hàng trống
        [TestMethod]
        public void DangNhap_GioHangTrong_CartCountBangKhong()
        {
            var result = controller.DangNhap(new taiKhoanUserModel
            {
                TenDangNhap = "tuabc",
                MatKhau = "123"
            });

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            Assert.AreEqual(
                0,
                controller.HttpContext.Session.GetInt32("CartCount"));
        }

        // Session giả lập dùng cho kiểm thử
        private sealed class TestSession : ISession
        {
            private readonly Dictionary<string, byte[]> data = new();

            public IEnumerable<string> Keys => data.Keys;
            public string Id => "test";
            public bool IsAvailable => true;

            public void Clear()
            {
                data.Clear();
            }

            public void Remove(string key)
            {
                data.Remove(key);
            }

            public void Set(string key, byte[] value)
            {
                data[key] = value;
            }

            public bool TryGetValue(string key, out byte[] value)
            {
                return data.TryGetValue(key, out value!);
            }

            public Task LoadAsync(
                CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task CommitAsync(
                CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }
        }
    }
}
