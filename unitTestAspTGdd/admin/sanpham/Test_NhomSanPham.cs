using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.adminController.nhomSanPhamController;
using webAspTgdd.Models.nhomsanpham;

namespace unitTestAspTGdd.nhomsanpham
{
    [TestClass]
    public class Test_NhomSanPham
    {
        private nhomSanPhamController controller = null!;
        private nhomSanPhamDBHandle db = null!;
        private int maNhom;

        [TestInitialize]
        public void SetUp()
        {
            var config = TestConfiguration.Configuration;

            controller = new nhomSanPhamController(config);
            db = new nhomSanPhamDBHandle(config);
            maNhom = 0;
        }

        [TestCleanup]
        public void TearDown()
        {
            controller?.Dispose();

            if (maNhom > 0)
            {
                db.DeleteNhom(maNhom);
            }
        }

        private nhomSanPhamModel TaoNhom()
        {
            return new nhomSanPhamModel
            {
                TenNhom = "Test_" + Guid.NewGuid().ToString("N")[..10],
                MoTa = "Nhóm sản phẩm kiểm thử"
            };
        }

        private int TaoNhomTrongDB()
        {
            var model = TaoNhom();

            Assert.IsTrue(db.AddNhom(model));

            var nhom = db.GetNhomSanPham()
                .Find(x => x.TenNhom == model.TenNhom);

            Assert.IsNotNull(nhom);

            maNhom = nhom.MaNhom;
            return maNhom;
        }

        [TestMethod]
        public void Index_TraVeViewDanhSach()
        {
            var result = controller.Index();

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("nhomSanPhamAdmin", ((ViewResult)result).ViewName);
            Assert.IsNotNull(((ViewResult)result).Model);
        }

        [TestMethod]
        public void Create_Get_TraVeView()
        {
            var result = controller.Create();

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("nhomSanPhamAdmin", ((ViewResult)result).ViewName);
        }

        [TestMethod]
        public void Create_DuLieuHopLe_ChuyenDenIndex()
        {
            var model = TaoNhom();

            var result = controller.Create(model);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            Assert.AreEqual("Index", ((RedirectToActionResult)result).ActionName);

            var nhom = db.GetNhomSanPham()
                .Find(x => x.TenNhom == model.TenNhom);

            Assert.IsNotNull(nhom);
            maNhom = nhom.MaNhom;
        }

        [TestMethod]
        public void Create_ModelKhongHopLe_TraVeView()
        {
            controller.ModelState.AddModelError("TenNhom", "Tên nhóm không hợp lệ.");

            var result = controller.Create(TaoNhom());

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("nhomSanPhamAdmin", ((ViewResult)result).ViewName);
        }

        [TestMethod]
        public void Edit_Get_NhomTonTai_TraVeView()
        {
            TaoNhomTrongDB();

            var result = controller.Edit(maNhom);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("nhomSanPhamAdmin", ((ViewResult)result).ViewName);
            Assert.IsNotNull(((ViewResult)result).Model);
        }

        [TestMethod]
        public void Edit_Get_NhomKhongTonTai_TraVeNotFound()
        {
            var result = controller.Edit(-999999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void Edit_DuLieuHopLe_ChuyenDenIndex()
        {
            TaoNhomTrongDB();

            var model = db.GetNhomById(maNhom)!;
            model.TenNhom = "Sua_" + Guid.NewGuid().ToString("N")[..10];
            model.MoTa = "Mô tả đã sửa";

            var result = controller.Edit(maNhom, model);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            Assert.AreEqual("Index", ((RedirectToActionResult)result).ActionName);

            var nhomSauSua = db.GetNhomById(maNhom);

            Assert.IsNotNull(nhomSauSua);
            Assert.AreEqual(model.TenNhom, nhomSauSua!.TenNhom);
            Assert.AreEqual(model.MoTa, nhomSauSua.MoTa);
        }

        [TestMethod]
        public void Edit_ModelKhongHopLe_TraVeView()
        {
            TaoNhomTrongDB();

            controller.ModelState.AddModelError("TenNhom", "Tên nhóm không hợp lệ.");

            var model = db.GetNhomById(maNhom)!;
            var result = controller.Edit(maNhom, model);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual("nhomSanPhamAdmin", ((ViewResult)result).ViewName);
        }

        [TestMethod]
        public void Delete_NhomTonTai_ChuyenDenIndex()
        {
            TaoNhomTrongDB();

            int idCanXoa = maNhom;
            var result = controller.Delete(idCanXoa);

            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            Assert.AreEqual("Index", ((RedirectToActionResult)result).ActionName);
            Assert.IsNull(db.GetNhomById(idCanXoa));

            maNhom = 0;
        }
    }
}
