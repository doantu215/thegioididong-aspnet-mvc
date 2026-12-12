namespace webAspTgdd.Models.nhanvien
{
    public class nhanVienModel
    {
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; } = string.Empty;
        public string? ChucVu { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public decimal Luong { get; set; }
        public string? Anh { get; set; }
        public string? CaLam { get; set; } 
    }
}