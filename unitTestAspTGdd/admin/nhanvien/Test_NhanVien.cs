
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Models.nhanvien;

namespace unitTestAspTGdd.nhanvien
{
    [TestClass]
    public class Test_NhanVien
    {
        private nhanVienDBHandle db = null!;
        private int maNhanVien;

        [TestInitialize]
        public void SetUp()
        {
            db = new nhanVienDBHandle(TestConfiguration.Configuration);
            maNhanVien = 0;
        }

        [TestCleanup]
        public void TearDown()
        {
            if (maNhanVien > 0)
                db.DeleteNhanVien(maNhanVien);
        }

        private nhanVienModel TaoNhanVien()
        {
            string maTest = Guid.NewGuid().ToString("N")[..8];

            return new nhanVienModel
            {
                TenNhanVien = "Test_" + maTest,
                ChucVu = "Nhân viên",
                SoDienThoai = "09" + Guid.NewGuid().ToString("N")[..8],
                Email = "test_" + maTest + "@gmail.com",
                DiaChi = "Địa chỉ kiểm thử",
                NgaySinh = new DateTime(2000, 1, 1),
                GioiTinh = true,
                Luong = 10000000,
                Anh = null,
                CaLam = "Sáng"
            };
        }

        private int TaoNhanVienTrongDB()
        {
            var model = TaoNhanVien();

            Assert.IsTrue(db.AddNhanVien(model));

            var nhanVien = db.GetNhanVien()
                .Find(x => x.Email == model.Email);

            Assert.IsNotNull(nhanVien);

            maNhanVien = nhanVien.MaNhanVien;
            return maNhanVien;
        }

        [TestMethod]
        public void Test_GetNhanVien_Success()
        {
            Assert.IsNotNull(db.GetNhanVien());
        }

        [TestMethod]
        public void Test_GetNhanVienById_Success()
        {
            int id = TaoNhanVienTrongDB();

            Assert.IsNotNull(db.GetNhanVienById(id));
        }

        [TestMethod]
        public void Test_GetNhanVienById_Fail()
        {
            Assert.IsNull(db.GetNhanVienById(-999999));
        }

        [TestMethod]
        public void Test_AddNhanVien_Success()
        {
            var model = TaoNhanVien();

            Assert.IsTrue(db.AddNhanVien(model));

            var nhanVien = db.GetNhanVien()
                .Find(x => x.Email == model.Email);

            Assert.IsNotNull(nhanVien);
            maNhanVien = nhanVien.MaNhanVien;
        }

        [TestMethod]
        public void Test_UpdateNhanVien_Success()
        {
            int id = TaoNhanVienTrongDB();
            var model = db.GetNhanVienById(id)!;

            model.TenNhanVien = "Test_Update_" + Guid.NewGuid().ToString("N")[..8];

            Assert.IsTrue(db.UpdateNhanVien(model));

            var updated = db.GetNhanVienById(id);

            Assert.IsNotNull(updated);
            Assert.AreEqual(model.TenNhanVien, updated.TenNhanVien);
        }

        [TestMethod]
        public void Test_UpdateNhanVien_Fail()
        {
            var model = TaoNhanVien();
            model.MaNhanVien = -999999;

            Assert.IsFalse(db.UpdateNhanVien(model));
        }

        [TestMethod]
        public void Test_DeleteNhanVien_Success()
        {
            int id = TaoNhanVienTrongDB();

            Assert.IsTrue(db.DeleteNhanVien(id));
            Assert.IsNull(db.GetNhanVienById(id));

            maNhanVien = 0;
        }

        [TestMethod]
        public void Test_DeleteNhanVien_Fail()
        {
            Assert.IsFalse(db.DeleteNhanVien(-999999));
        }
    }
}
