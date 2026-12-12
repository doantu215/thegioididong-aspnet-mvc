
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Models.sanpham;

namespace unitTestAspTGdd.sanpham
{
    [TestClass]
    public class Test_SanPham
    {
        private sanPhamDBHandle db = null!;

        [TestInitialize]
        public void SetUp()
        {
            db = new sanPhamDBHandle(TestConfiguration.Configuration);
        }

        [TestMethod]
        public void Test_SearchSP_Success()
        {
            Assert.IsNotNull(db.GetSanPham());
        }

        [TestMethod]
        public void Test_SearchSP_Fail()
        {
            Assert.IsFalse(
                db.GetSanPham().Exists(x => x.MaSanPham == -999999)
            );
        }

        [TestMethod]
        public void Test_NhomSP_Success()
        {
            Assert.IsNotNull(db.GetDanhSachNhom());
        }

        [TestMethod]
        public void Test_NhomSP_Fail()
        {
            Assert.IsFalse(db.NhomTonTai(-999999));
        }

        [TestMethod]
        public void Test_GetSanPhamById_Success()
        {
            var danhSach = db.GetSanPham();

            Assert.IsTrue(danhSach.Count > 0);

            var result = db.GetSanPhamById(danhSach[0].MaSanPham);

            Assert.IsNotNull(result);
        }
    }
}
