namespace webAspTgdd.Models;

public class taiKhoanUserModel
{
    public int MaUser { get; set; }

    // Thông tin đăng ký
    public string TenDangNhap { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string MatKhau { get; set; } = string.Empty;

    public string? NhapLaiMatKhau { get; set; }

    // Thông tin cá nhân chỉnh sửa sau khi đăng nhập
    public string? HoTen { get; set; } 

    public string? SDT { get; set; }

    public string? DiaChi { get; set; }
}