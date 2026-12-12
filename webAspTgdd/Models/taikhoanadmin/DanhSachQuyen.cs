namespace webAspTgdd.Models.admin
{
    public static class DanhSachQuyen
    {
        public static readonly Dictionary<string, string> AllQuyen = new()
        {
            { "thongke",     "Thống kê" },
            { "nhomsanpham", "Nhóm sản phẩm" },
            { "sanpham",     "Sản phẩm" },
            { "donhang",     "Quản lý Đơn hàng" },
            { "khachhang",   "Khách hàng" },
            { "nhanvien",    "Nhân viên" },
            { "tintuc",      "Tin tức" },
            { "lienhe",      "Quản lý Liên hệ" },
            { "taikhoan",    "Quản lý Tài khoản" },
        };

        public static string GetTen(string key)
            => AllQuyen.TryGetValue(key, out var ten) ? ten : key;
    }
}