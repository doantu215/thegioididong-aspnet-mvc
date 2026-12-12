
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.user.xemdanhsachsanpham
{
    [TestClass]
    [DoNotParallelize]
    public class Test_ChiTietSanPhamUser
    {
        private chiTietSanPhamController controller = null!;
        private sanPhamDBHandle db = null!;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;

            controller = new chiTietSanPhamController(config);
            db = new sanPhamDBHandle(config);

            var httpContext = new DefaultHttpContext();
            httpContext.Session = new TestSession();

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();
        }

        // 1. Kiểm tra hiển thị chi tiết sản phẩm
        [TestMethod]
        public void Index_SanPhamTonTai_TraVeViewChiTiet()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            var result = controller.Index(sanPham.MaSanPham);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("chiTietSanPham", ((ViewResult)result).ViewName);
            Assert.IsNotNull(((ViewResult)result).Model);
        }

        // 2. Kiểm tra thông tin chi tiết sản phẩm
        [TestMethod]
        public void Index_ThongTinSanPhamChinhXac()
        {
            var sanPhamDB = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPhamDB);

            var result = controller.Index(sanPhamDB.MaSanPham) as ViewResult;
            Assert.IsNotNull(result);

            var sanPham = result.Model as sanPhamModel;
            Assert.IsNotNull(sanPham);

            Assert.AreEqual(sanPhamDB.MaSanPham, sanPham.MaSanPham);
            Assert.AreEqual(sanPhamDB.TenSanPham, sanPham.TenSanPham);
            Assert.AreEqual(sanPhamDB.DonGia, sanPham.DonGia);
            Assert.AreEqual(sanPhamDB.Anh, sanPham.Anh);
            Assert.AreEqual(sanPhamDB.MoTa, sanPham.MoTa);
            Assert.AreEqual(sanPhamDB.MaNhom, sanPham.MaNhom);
            Assert.AreEqual(sanPhamDB.TenNhom, sanPham.TenNhom);
        }

        // 3. Kiểm tra sản phẩm không tồn tại
        [TestMethod]
        public void Index_SanPhamKhongTonTai_TraVeNotFound()
        {
            var result = controller.Index(-999999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        // 4. Kiểm tra danh sách sản phẩm cùng nhóm
        [TestMethod]
        public void Index_SanPhamCungNhom_TraVeDungDanhSach()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            var result = controller.Index(sanPham.MaSanPham) as ViewResult;
            Assert.IsNotNull(result);

            var danhSach = result.ViewData["SanPhamCungNhom"] as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);

            Assert.IsTrue(danhSach.All(x =>
                x.MaNhom == sanPham.MaNhom &&
                x.MaSanPham != sanPham.MaSanPham));
        }

        // 5. Kiểm tra API lấy thông tin sản phẩm
        [TestMethod]
        public void GetThongTinSanPham_SanPhamTonTai_TraVeJson()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            var result = controller.GetThongTinSanPham(sanPham.MaSanPham);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.IsNotNull(((JsonResult)result).Value);
        }

        // 6. Kiểm tra API sản phẩm không tồn tại
        [TestMethod]
        public void GetThongTinSanPham_SanPhamKhongTonTai_TraVeNotFound()
        {
            var result = controller.GetThongTinSanPham(-999999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        // 7. Kiểm tra thông tin đơn giá và số lượng sản phẩm
        [TestMethod]
        public void GetThongTinSanPham_ThongTinChinhXac()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            var result = controller.GetThongTinSanPham(sanPham.MaSanPham) as JsonResult;
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);

            var json = JsonSerializer.Serialize(result.Value);
            using var document = JsonDocument.Parse(json);

            var root = document.RootElement;

            Assert.AreEqual(sanPham.MaSanPham, root.GetProperty("MaSanPham").GetInt32());
            Assert.AreEqual(sanPham.DonGia, root.GetProperty("DonGia").GetDecimal());
            Assert.AreEqual(sanPham.SoLuong, root.GetProperty("SoLuong").GetInt32());
        }
    }

    // Session giả lập phục vụ kiểm thử
    public class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> data = new();

        public IEnumerable<string> Keys => data.Keys;
        public string Id => "TestSession";
        public bool IsAvailable => true;

        public void Clear() => data.Clear();

        public Task CommitAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task LoadAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Remove(string key) => data.Remove(key);

        public void Set(string key, byte[] value)
            => data[key] = value;

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out byte[] value)
            => data.TryGetValue(key, out value!);
    }
}
