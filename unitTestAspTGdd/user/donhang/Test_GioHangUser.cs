
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.giohang
{
    [TestClass]
    [DoNotParallelize]
    public class Test_GioHangUser
    {
        private gioHangUserController controller = null!;
        private sanPhamDBHandle db = null!;
        private TestSessionGioHang session = null!;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;
            controller = new gioHangUserController(config);
            db = new sanPhamDBHandle(config);
            session = new TestSessionGioHang();

            var httpContext = new DefaultHttpContext();
            httpContext.Session = session;
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();
        }

        // 1. Chưa đăng nhập thì chuyển đến trang đăng nhập
        [TestMethod]
        public void Index_ChuaDangNhap_ChuyenDenDangNhap()
        {
            var result = controller.Index() as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("DangNhap", result.ActionName);
            Assert.AreEqual("taiKhoanUser", result.ControllerName);
        }

        // 2. Đăng nhập và giỏ hàng trống
        [TestMethod]
        public void Index_GioHangTrong_TraVeDanhSachRong()
        {
            session.SetInt32("MaUser", 1);

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("gioHangUser", result.ViewName);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);
            Assert.AreEqual(0, danhSach.Count);
        }

        // 3. Hiển thị sản phẩm trong giỏ hàng
        [TestMethod]
        public void Index_GioHangCoSanPham_HienThiDungDanhSach()
        {
            session.SetInt32("MaUser", 1);

            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            var gioHang = new List<sanPhamModel> { sanPham };
            session.SetString("GioHang", JsonSerializer.Serialize(gioHang));

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            var danhSach = result.Model as List<sanPhamModel>;

            Assert.IsNotNull(danhSach);
            Assert.AreEqual(1, danhSach.Count);
            Assert.AreEqual(sanPham.MaSanPham, danhSach[0].MaSanPham);
        }

        // 4. Chưa đăng nhập thì không được thêm sản phẩm
        [TestMethod]
        public void Them_ChuaDangNhap_TraVeYeuCauDangNhap()
        {
            var result = controller.Them(1, 1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsTrue(KiemTraJson(result, "success", false));
            Assert.IsTrue(KiemTraJson(result, "requireLogin", true));
        }

        // 5. Thêm sản phẩm hợp lệ vào giỏ hàng
        [TestMethod]
        public void Them_SanPhamHopLe_ThemVaoGioHang()
        {
            session.SetInt32("MaUser", 1);

            var sanPham = db.GetSanPham()
                .FirstOrDefault(x => db.GetTonKhoThucTe(x.MaSanPham) > 0);

            Assert.IsNotNull(sanPham);

            var result = controller.Them(sanPham.MaSanPham, 1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsTrue(KiemTraJson(result, "success", true));
            Assert.AreEqual(1, session.GetInt32("CartCount"));

            var gioHangJson = session.GetString("GioHang");
            Assert.IsFalse(string.IsNullOrEmpty(gioHangJson));

            var gioHang = JsonSerializer.Deserialize<List<sanPhamModel>>(gioHangJson!);
            Assert.IsNotNull(gioHang);
            Assert.AreEqual(1, gioHang.Count);
            Assert.AreEqual(sanPham.MaSanPham, gioHang[0].MaSanPham);
            Assert.AreEqual(1, gioHang[0].SoLuong);
        }

        // 6. Không cho thêm vượt quá tồn kho
        [TestMethod]
        public void Them_SoLuongVuotTonKho_TraVeThatBai()
        {
            session.SetInt32("MaUser", 1);

            var sanPham = db.GetSanPham()
                .FirstOrDefault(x => db.GetTonKhoThucTe(x.MaSanPham) >= 0);

            Assert.IsNotNull(sanPham);

            int tonKho = db.GetTonKhoThucTe(sanPham.MaSanPham);
            var result = controller.Them(sanPham.MaSanPham, tonKho + 1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsTrue(KiemTraJson(result, "success", false));
        }

        // 7. Cập nhật số lượng sản phẩm trong giỏ hàng
        [TestMethod]
        public void CapNhatSoLuong_SanPhamTonTai_CapNhatThanhCong()
        {
            var sanPham = db.GetSanPham()
                .FirstOrDefault(x => db.GetTonKhoThucTe(x.MaSanPham) > 0);

            Assert.IsNotNull(sanPham);

            int tonKho = db.GetTonKhoThucTe(sanPham.MaSanPham);
            int soLuongMoi = Math.Min(2, tonKho);

            sanPham.SoLuong = 1;
            session.SetString("GioHang", JsonSerializer.Serialize(
                new List<sanPhamModel> { sanPham }));

            var result = controller.CapNhatSoLuong(sanPham.MaSanPham, soLuongMoi) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsTrue(KiemTraJson(result, "success", true));

            var gioHang = JsonSerializer.Deserialize<List<sanPhamModel>>(
                session.GetString("GioHang")!);

            Assert.IsNotNull(gioHang);
            Assert.AreEqual(soLuongMoi, gioHang[0].SoLuong);
            Assert.AreEqual(soLuongMoi, session.GetInt32("CartCount"));
        }

        // 8. Cập nhật sản phẩm không tồn tại trong giỏ hàng
        [TestMethod]
        public void CapNhatSoLuong_SanPhamKhongCoTrongGio_TraVeThatBai()
        {
            var result = controller.CapNhatSoLuong(999999, 1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsTrue(KiemTraJson(result, "success", false));
        }

        // 9. Xóa một sản phẩm khỏi giỏ hàng
        [TestMethod]
        public void Xoa_SanPhamTonTai_XoaKhoiGioHang()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            session.SetString("GioHang", JsonSerializer.Serialize(
                new List<sanPhamModel> { sanPham }));

            var result = controller.Xoa(sanPham.MaSanPham) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);

            var gioHang = JsonSerializer.Deserialize<List<sanPhamModel>>(
                session.GetString("GioHang")!);

            Assert.IsNotNull(gioHang);
            Assert.AreEqual(0, gioHang.Count);
            Assert.AreEqual(0, session.GetInt32("CartCount"));
        }

        // 10. Xóa toàn bộ giỏ hàng
        [TestMethod]
        public void XoaTatCa_GioHangCoSanPham_XoaToanBo()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            session.SetString("GioHang", JsonSerializer.Serialize(
                new List<sanPhamModel> { sanPham }));
            session.SetInt32("CartCount", 1);

            var result = controller.XoaTatCa() as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
            Assert.IsNull(session.GetString("GioHang"));
            Assert.AreEqual(0, session.GetInt32("CartCount"));
        }

        // Kiểm tra dữ liệu JSON
        private bool KiemTraJson(JsonResult result, string key, bool expected)
        {
            var json = JsonSerializer.Serialize(result.Value);
            using var document = JsonDocument.Parse(json);

            return document.RootElement.GetProperty(key).GetBoolean() == expected;
        }
    }

    // Session giả dùng trong kiểm thử
    public class TestSessionGioHang : ISession
    {
        private readonly Dictionary<string, byte[]> data = new();

        public IEnumerable<string> Keys => data.Keys;
        public string Id => "TestSessionGioHang";
        public bool IsAvailable => true;

        public void Clear() => data.Clear();

        public Task CommitAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task LoadAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Remove(string key) => data.Remove(key);

        public void Set(string key, byte[] value) => data[key] = value;

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out byte[] value)
            => data.TryGetValue(key, out value!);
    }
}
