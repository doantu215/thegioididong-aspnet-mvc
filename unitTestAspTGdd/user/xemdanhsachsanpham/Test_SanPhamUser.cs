
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.sanpham
{
    [TestClass]
    [DoNotParallelize]
    public class Test_SanPhamUser
    {
        private sanPhamUserController controller = null!;
        private sanPhamDBHandle db = null!;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;
            controller = new sanPhamUserController(config);
            db = new sanPhamDBHandle(config);
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();
        }

        // 1. Kiểm tra hiển thị danh sách sản phẩm
        [TestMethod]
        public void Index_HienThiDanhSachSanPham()
        {
            var result = controller.Index(null, null);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("sanPham", ((ViewResult)result).ViewName);
            Assert.IsNotNull(((ViewResult)result).Model);
        }

        // 2. Kiểm tra danh sách sản phẩm đầy đủ
        [TestMethod]
        public void Index_DanhSachSanPhamDayDu()
        {
            var result = controller.Index(null, null) as ViewResult;
            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);

            var danhSachDB = db.GetSanPham();
            Assert.AreEqual(danhSachDB.Count, danhSach.Count);
        }

        // 3. Kiểm tra thông tin từng sản phẩm
        [TestMethod]
        public void Index_ThongTinSanPhamChinhXac()
        {
            var result = controller.Index(null, null) as ViewResult;
            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);

            var danhSachDB = db.GetSanPham();

            foreach (var sp in danhSach)
            {
                var spDB = danhSachDB.FirstOrDefault(x => x.MaSanPham == sp.MaSanPham);

                Assert.IsNotNull(spDB);
                Assert.AreEqual(spDB.TenSanPham, sp.TenSanPham);
                Assert.AreEqual(spDB.SoLuong, sp.SoLuong);
                Assert.AreEqual(spDB.DonGia, sp.DonGia);
                Assert.AreEqual(spDB.Anh, sp.Anh);
                Assert.AreEqual(spDB.MoTa, sp.MoTa);
                Assert.AreEqual(spDB.LaHot, sp.LaHot);
                Assert.AreEqual(spDB.MaNhom, sp.MaNhom);
                Assert.AreEqual(spDB.TenNhom, sp.TenNhom);
            }
        }

        // 4. Kiểm tra sắp xếp sản phẩm theo mã giảm dần
        [TestMethod]
        public void Index_SapXepSanPhamTheoMaGiamDan()
        {
            var result = controller.Index(null, null) as ViewResult;
            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);

            var danhSachDB = db.GetSanPham()
                .OrderByDescending(x => x.MaSanPham).ToList();

            CollectionAssert.AreEqual(danhSachDB, danhSach);
        }
    }
}
