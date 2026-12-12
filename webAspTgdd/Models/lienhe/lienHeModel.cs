using System;
using System.Collections.Generic;

namespace webAspTgdd.Models.lienhe
{
    public class lienHeModel
    {
        public int MaLienHe { get; set; }
        public int? MaUser { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SDT { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string TrangThai { get; set; } = "chua_xu_ly";
        
        // Đánh dấu người gửi có phải nhân viên không (dựa vào bảng PhanQuyen)
        public bool LaNhanVien { get; set; } 

        // Danh sách tệp đính kèm
        public List<tepTinModel> DanhSachTep { get; set; } = new List<tepTinModel>();
    }

    public class tepTinModel
    {
        public int MaTepTin { get; set; }
        public int MaLienHe { get; set; }
        public string DuongDan { get; set; } = string.Empty;
        public string LoaiTep { get; set; } = "image"; 
    }
}