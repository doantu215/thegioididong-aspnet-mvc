using MySqlConnector;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System;

namespace webAspTgdd.Models.admin
{
    public class phanQuyenDBHandle
    {
        private readonly string _conn;

        public phanQuyenDBHandle(IConfiguration cfg)
        {
            _conn = cfg.GetConnectionString("KetNoiSQL")!;
        }

        // 1. Kiểm tra đăng nhập (ĐÃ THÊM LƯU GIỜ ĐĂNG NHẬP)
        public phanQuyenModel? KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            const string sql = @"
                SELECT pq.MaNhanVien, pq.TenDangNhap, pq.MatKhau, pq.Quyen, pq.LanDangNhapCuoi,
                       COALESCE(nv.TenNhanVien, pq.TenDangNhap) AS TenNhanVien
                FROM PhanQuyen pq
                LEFT JOIN NhanVien nv ON pq.MaNhanVien = nv.MaNhanVien
                WHERE TRIM(pq.TenDangNhap) = @u AND TRIM(pq.MatKhau) = @p";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@u", tenDangNhap);
            cmd.Parameters.AddWithValue("@p", matKhau);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var quyenRaw = reader["Quyen"]?.ToString() ?? "";
                var model = new phanQuyenModel
                {
                    MaNhanVien  = Convert.ToInt32(reader["MaNhanVien"]),
                    TenDangNhap = reader["TenDangNhap"].ToString()!,
                    MatKhau     = reader["MatKhau"].ToString()!,
                    TenNhanVien = reader["TenNhanVien"].ToString()!,
                    DanhSachQuyen = quyenRaw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(s => s.Trim()).ToList()
                };
                reader.Close(); // Đóng reader trước khi UPDATE

                // Cập nhật thời gian đăng nhập
                using var cmdUpdate = new MySqlCommand("UPDATE PhanQuyen SET LanDangNhapCuoi = NOW() WHERE MaNhanVien = @m", connection);
                cmdUpdate.Parameters.AddWithValue("@m", model.MaNhanVien);
                cmdUpdate.ExecuteNonQuery();

                return model;
            }
            return null;
        }

        // 2. Lấy danh sách tài khoản (ĐÃ THÊM LẤY GIỜ ĐĂNG NHẬP)
        public List<phanQuyenModel> LayDanhSachTaiKhoan()
        {
            var list = new List<phanQuyenModel>();
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            const string sql = @"
                SELECT pq.MaNhanVien, pq.TenDangNhap, pq.MatKhau, pq.Quyen, pq.LanDangNhapCuoi,
                       COALESCE(nv.TenNhanVien, pq.TenDangNhap) AS TenNhanVien
                FROM PhanQuyen pq
                LEFT JOIN NhanVien nv ON pq.MaNhanVien = nv.MaNhanVien
                ORDER BY pq.MaNhanVien";

            using var cmd = new MySqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var quyenRaw = reader["Quyen"]?.ToString() ?? "";
                list.Add(new phanQuyenModel
                {
                    MaNhanVien  = Convert.ToInt32(reader["MaNhanVien"]),
                    TenDangNhap = reader["TenDangNhap"].ToString()!,
                    MatKhau     = reader["MatKhau"].ToString()!,
                    TenNhanVien = reader["TenNhanVien"].ToString()!,
                    // Đọc thời gian đăng nhập cuối
                    LanDangNhapCuoi = reader["LanDangNhapCuoi"] == DBNull.Value ? null : Convert.ToDateTime(reader["LanDangNhapCuoi"]),
                    DanhSachQuyen = quyenRaw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(s => s.Trim()).ToList()
                });
            }
            return list;
        }

        // 3. Lấy danh sách nhân viên CHƯA CÓ TÀI KHOẢN
        public List<NhanVienChuaCoTK> LayNhanVienChuaCoTaiKhoan()
        {
            var list = new List<NhanVienChuaCoTK>();
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            const string sql = @"
                SELECT nv.MaNhanVien, nv.TenNhanVien
                FROM NhanVien nv
                LEFT JOIN PhanQuyen pq ON nv.MaNhanVien = pq.MaNhanVien
                WHERE pq.MaNhanVien IS NULL
                ORDER BY nv.MaNhanVien";

            using var cmd = new MySqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new NhanVienChuaCoTK
                {
                    MaNhanVien = Convert.ToInt32(reader["MaNhanVien"]),
                    TenNhanVien = reader["TenNhanVien"].ToString()!
                });
            }
            return list;
        }

        // 4. Cập nhật quyền
        public bool CapNhatQuyen(int maNhanVien, List<string> dsQuyen)
        {
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            string quyenStr = string.Join(",", dsQuyen);
            using var cmd = new MySqlCommand(
                "UPDATE PhanQuyen SET Quyen = @q WHERE MaNhanVien = @m", connection);
            cmd.Parameters.AddWithValue("@q", quyenStr);
            cmd.Parameters.AddWithValue("@m", maNhanVien);
            return cmd.ExecuteNonQuery() > 0;
        }

        // 5. Cập nhật tài khoản (Tên đăng nhập + Mật khẩu)
        public bool CapNhatTaiKhoan(int maNhanVien, string tenDangNhap, string matKhau)
        {
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            using (var check = new MySqlCommand("SELECT COUNT(*) FROM PhanQuyen WHERE TenDangNhap = @u AND MaNhanVien != @m", connection))
            {
                check.Parameters.AddWithValue("@u", tenDangNhap);
                check.Parameters.AddWithValue("@m", maNhanVien);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return false; 
            }

            using var cmd = new MySqlCommand(
                "UPDATE PhanQuyen SET TenDangNhap = @u, MatKhau = @p WHERE MaNhanVien = @m", connection);
            cmd.Parameters.AddWithValue("@u", tenDangNhap);
            cmd.Parameters.AddWithValue("@p", matKhau);
            cmd.Parameters.AddWithValue("@m", maNhanVien);
            return cmd.ExecuteNonQuery() > 0;
        }

        // 6. Thêm tài khoản mới
        public (bool ok, string msg) ThemTaiKhoan(string tenDangNhap, string matKhau, int maNhanVien)
        {
            using var connection = new MySqlConnection(_conn);
            connection.Open();

            using (var check = new MySqlCommand("SELECT COUNT(*) FROM PhanQuyen WHERE TenDangNhap = @u", connection))
            {
                check.Parameters.AddWithValue("@u", tenDangNhap);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return (false, "Tên đăng nhập đã tồn tại!");
            }

            using (var check = new MySqlCommand("SELECT COUNT(*) FROM NhanVien WHERE MaNhanVien = @m", connection))
            {
                check.Parameters.AddWithValue("@m", maNhanVien);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    return (false, "Mã nhân viên không tồn tại!");
            }

            using (var check = new MySqlCommand("SELECT COUNT(*) FROM PhanQuyen WHERE MaNhanVien = @m", connection))
            {
                check.Parameters.AddWithValue("@m", maNhanVien);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return (false, "Nhân viên này đã có tài khoản!");
            }

            using var cmd = new MySqlCommand(
                "INSERT INTO PhanQuyen (MaNhanVien, TenDangNhap, MatKhau, Quyen) VALUES (@m, @u, @p, '')", connection);
            cmd.Parameters.AddWithValue("@m", maNhanVien);
            cmd.Parameters.AddWithValue("@u", tenDangNhap);
            cmd.Parameters.AddWithValue("@p", matKhau);

            return cmd.ExecuteNonQuery() > 0
                ? (true, "Tạo tài khoản thành công!")
                : (false, "Tạo thất bại!");
        }

        // 7. Xóa tài khoản
        public bool XoaTaiKhoan(int maNhanVien)
        {
            using var connection = new MySqlConnection(_conn);
            connection.Open();
            using var cmd = new MySqlCommand("DELETE FROM PhanQuyen WHERE MaNhanVien = @m", connection);
            cmd.Parameters.AddWithValue("@m", maNhanVien);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}