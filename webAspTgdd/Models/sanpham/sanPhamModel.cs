namespace webAspTgdd.Models.sanpham;

public class sanPhamModel
{
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public string? Anh { get; set; }
    public string? MoTa { get; set; }
    public bool LaHot { get; set; }
    public int MaNhom { get; set; }
    public string TenNhom { get; set; } = string.Empty;
}