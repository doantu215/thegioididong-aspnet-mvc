
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using unitTestAspTGdd;
using unitTestAspTGdd.donhang;
using webAspTgdd.Controllers.userController;

namespace unitTestAspTGdd.user.donhang
{
    [TestClass]
    [DoNotParallelize]
    public class Test_ThanhToanUser
    {
        private thanhToanUserController controller = null!;
        private const int maUser = 1;

        [TestInitialize]
        public void SetUp()
        {
            controller = new thanhToanUserController(TestConfiguration.Configuration);
        }

        private void GanContext(int? idUser)
        {
            TestWebContextDonHang.Attach(controller, idUser);
        }

        // 1. Chua dang nhap khi truy cap thanh toan
        [TestMethod]
        public void Index_ChuaDangNhap_ChuyenDenDangNhap()
        {
            GanContext(null);
            var result = controller.Index();
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("DangNhap", redirect.ActionName);
            Assert.AreEqual("taiKhoanUser", redirect.ControllerName);
        }

        // 2. Gio hang trong khi truy cap thanh toan
        [TestMethod]
        public void Index_GioHangTrong_ChuyenDenGioHang()
        {
            GanContext(maUser);
            var result = controller.Index();
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("gioHangUser", redirect.ControllerName);
        }

        // 3. Chua dang nhap khi dat hang
        [TestMethod]
        public void DatHang_ChuaDangNhap_ChuyenDenDangNhap()
        {
            GanContext(null);
            var result = controller.DatHang("Nguyen Van A", "0987654321", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("DangNhap", redirect.ActionName);
            Assert.AreEqual("taiKhoanUser", redirect.ControllerName);
        }

        // 4. Ten nguoi nhan de trong
        [TestMethod]
        public void DatHang_TenNguoiNhanTrong_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("", "0987654321", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Vui lòng nhập tên người nhận.", controller.TempData["Loi"]);
        }

        // 5. Ten nguoi nhan chi co khoang trang
        [TestMethod]
        public void DatHang_TenNguoiNhanKhoangTrang_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("     ", "0987654321", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Vui lòng nhập tên người nhận.", controller.TempData["Loi"]);
        }

        // 6. So dien thoai khong du 10 so
        [TestMethod]
        public void DatHang_SoDienThoaiKhongDu10So_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "098765432", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.IsNotNull(controller.TempData["Loi"]);
        }

        // 7. So dien thoai sai dau so
        [TestMethod]
        public void DatHang_SoDienThoaiSaiDauSo_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "0198765432", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.IsNotNull(controller.TempData["Loi"]);
        }

        // 8. So dien thoai de trong
        [TestMethod]
        public void DatHang_SoDienThoaiTrong_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "", "Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.IsNotNull(controller.TempData["Loi"]);
        }

        // 9. Dia chi de trong
        [TestMethod]
        public void DatHang_DiaChiTrong_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "0987654321", "", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Vui lòng nhập địa chỉ.", controller.TempData["Loi"]);
        }

        // 10. Dia chi chi co khoang trang
        [TestMethod]
        public void DatHang_DiaChiKhoangTrang_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "0987654321", "     ", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Vui lòng nhập địa chỉ.", controller.TempData["Loi"]);
        }

        // 11. Phuong xa khong thuoc thanh pho
        // Test nay phat hien controller chua kiem tra tinh hop le cua dia chi
        [TestMethod]
        public void DatHang_PhuongXaKhongThuocThanhPho_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "0987654321", "Phuong Hoan Kiem, Thanh pho Ha Noi", "", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Địa chỉ phường/xã không thuộc thành phố đã chọn.", controller.TempData["Loi"]);
        }

        // 12. Ma giam gia khong ton tai
        // Test nay phat hien controller chua kiem tra ma giam gia
        [TestMethod]
        public void DatHang_MaGiamGiaKhongTonTai_TraVeThatBai()
        {
            GanContext(maUser);
            var result = controller.DatHang("Nguyen Van A", "0987654321", "Ha Noi", "MA_KHONG_TON_TAI_999", "cod", false, 0, 1);
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Mã giảm giá không tồn tại.", controller.TempData["Loi"]);
        }
    }
}
