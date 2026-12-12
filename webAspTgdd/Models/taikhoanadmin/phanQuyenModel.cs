namespace webAspTgdd.Models.admin
{
    public class phanQuyenModel
    {
        public int MaNhanVien { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string TenNhanVien { get; set; } = string.Empty;
        
        // THÊM DÒNG NÀY ĐỂ LƯU GIỜ ĐĂNG NHẬP
        public DateTime? LanDangNhapCuoi { get; set; } 
        
        public List<string> DanhSachQuyen { get; set; } = new List<string>();
    }

    // Class này giữ nguyên
    public class NhanVienChuaCoTK
    {
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; } = string.Empty;
    }
}