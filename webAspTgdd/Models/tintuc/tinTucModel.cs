using System;

namespace webAspTgdd.Models.tintuc
{
    public class tinTucModel
    {
        public int MaTinTuc { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public string? Anh { get; set; }
        public DateTime NgayDang { get; set; }
        public string TrangThai { get; set; } = "hien_thi";
    }
}