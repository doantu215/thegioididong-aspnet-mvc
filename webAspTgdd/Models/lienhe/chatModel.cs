using System;

namespace webAspTgdd.Models.lienhe
{
    public class chatModel
    {
        public int MaLienHe { get; set; }
        public int? MaUser { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string LoaiNguoiGui { get; set; } = "user";
        
    
        public string? DuongDanTep { get; set; }
        public string? LoaiTep { get; set; }
    }
}