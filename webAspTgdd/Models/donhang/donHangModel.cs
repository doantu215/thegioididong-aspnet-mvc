using System;
using System.Collections.Generic;

namespace webAspTgdd.Models.donhang;

public class donHangModel
{
    public int MaDonHang { get; set; }
    public int MaUser { get; set; }
    public string NguoiNhan { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public string PhuongThucThanhToan { get; set; } = "cod";
    public decimal TongTienSanPham { get; set; }
    public decimal PhiVanChuyen { get; set; }
    public decimal TongThanhToan { get; set; }
    public string TrangThai { get; set; } = "cho_xac_nhan";
    public DateTime NgayDat { get; set; }
    public List<chiTietDonHangModel> ChiTiet { get; set; } = new();
}

public class chiTietDonHangModel
{
    public int MaChiTiet { get; set; }
    public int MaDonHang { get; set; }
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public string? Anh { get; set; }
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public decimal ThanhTien => DonGia * SoLuong;
}