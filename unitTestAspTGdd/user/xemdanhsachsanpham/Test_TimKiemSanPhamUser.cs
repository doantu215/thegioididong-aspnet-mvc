
using System;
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
    public class Test_TimKiemSanPhamUser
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

        // 1. Tìm kiếm sản phẩm theo tên
        [TestMethod]
        public void TimKiem_TuKhoaHopLe_TraVeDungSanPham()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            string tuKhoa = sanPham.TenSanPham;
            var result = controller.Index(null, tuKhoa) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("sanPham", result.ViewName);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Count > 0);
            Assert.IsTrue(danhSach.All(x => x.TenSanPham.ToLower().Contains(tuKhoa.Trim().ToLower())));
        }

        // 2. Tìm kiếm sản phẩm không tồn tại
        [TestMethod]
        public void TimKiem_TuKhoaKhongTonTai_TraVeDanhSachRong()
        {
            string tuKhoa = "KhongCoSanPham_" + Guid.NewGuid().ToString("N");
            var result = controller.Index(null, tuKhoa) as ViewResult;

            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);
            Assert.AreEqual(0, danhSach.Count);
        }

        // 3. Tìm kiếm không phân biệt chữ hoa chữ thường
        [TestMethod]
        public void TimKiem_KhongPhanBietHoaThuong()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            string tuKhoa = sanPham.TenSanPham.ToUpper();
            var result = controller.Index(null, tuKhoa) as ViewResult;

            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Count > 0);
            Assert.IsTrue(danhSach.All(x => x.TenSanPham.ToLower().Contains(tuKhoa.ToLower())));
        }

        // 4. Tìm kiếm với từ khóa có khoảng trắng đầu cuối
        [TestMethod]
        public void TimKiem_TuKhoaCoKhoangTrang_TraVeDungSanPham()
        {
            var sanPham = db.GetSanPham().FirstOrDefault();
            Assert.IsNotNull(sanPham);

            string tuKhoa = "  " + sanPham.TenSanPham + "  ";
            var result = controller.Index(null, tuKhoa) as ViewResult;

            Assert.IsNotNull(result);

            var danhSach = result.Model as List<sanPhamModel>;
            Assert.IsNotNull(danhSach);
            Assert.IsTrue(danhSach.Count > 0);
            Assert.IsTrue(danhSach.All(x => x.TenSanPham.ToLower().Contains(tuKhoa.Trim().ToLower())));
        }
    }
}
