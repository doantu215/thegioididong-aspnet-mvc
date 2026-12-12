using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.lienhe
{
    public class chatDBHandle
    {
        private readonly string connectionString;

        public chatDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        // 1. Lấy lịch sử chat của 1 user (Đã lấy thêm HoTen)
        public List<chatModel> GetChatByUser(int maUser)
        {
            var list = new List<chatModel>();
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(@"
                    SELECT l.*, 
                           t.DuongDan AS TepDuongDan, 
                           t.LoaiTep AS TepLoaiTep
                    FROM LienHe l
                    LEFT JOIN LienHe_TepTin t ON l.MaLienHe = t.MaLienHe
                    WHERE l.MaUser = @MaUser 
                    ORDER BY l.NgayGui ASC", con);

                cmd.Parameters.AddWithValue("@MaUser", maUser);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new chatModel
                        {
                            MaLienHe = (int)reader["MaLienHe"],
                            MaUser = reader["MaUser"] == DBNull.Value ? null : (int?)reader["MaUser"],
                            
                            // Xử lý nếu tên bị trống
                            HoTen = reader["HoTen"] == DBNull.Value ? "Khách hàng" : reader["HoTen"].ToString()!,
                            
                            NoiDung = reader["NoiDung"].ToString()!,
                            NgayGui = (DateTime)reader["NgayGui"],
                            LoaiNguoiGui = reader["LoaiNguoiGui"]?.ToString() ?? "user",
                            DuongDanTep = reader["TepDuongDan"] == DBNull.Value ? null : reader["TepDuongDan"].ToString(),
                            LoaiTep = reader["TepLoaiTep"] == DBNull.Value ? null : reader["TepLoaiTep"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // 2. Lấy danh sách phòng chat bên trái (Đã dùng LEFT JOIN)
        public List<chatModel> GetAllPhong()
        {
            var list = new List<chatModel>();
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(@"
                    SELECT l.MaUser, u.HoTen, l.NoiDung, l.NgayGui, l.LoaiNguoiGui 
                    FROM LienHe l
                    LEFT JOIN TaiKhoanUser u ON l.MaUser = u.MaUser
                    WHERE l.MaLienHe IN (SELECT MAX(MaLienHe) FROM LienHe GROUP BY MaUser)
                    ORDER BY l.NgayGui DESC", con);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new chatModel
                        {
                            MaUser = (int)reader["MaUser"],
                            HoTen = reader["HoTen"] == DBNull.Value ? "Khách hàng" : reader["HoTen"].ToString()!,
                            NoiDung = reader["NoiDung"].ToString()!,
                            NgayGui = (DateTime)reader["NgayGui"],
                            LoaiNguoiGui = reader["LoaiNguoiGui"]?.ToString() ?? "user"
                        });
                    }
                }
            }
            return list;
        }

        // 3. Gửi tin nhắn mới (Admin hoặc User)
        public bool SendTinNhan(int maUser, string noiDung, string loaiNguoiGui, string? duongDanTep = null, string? loaiTep = null, 
                                string? hoTen = null, string? email = null, string? sdt = null, string? diaChi = null)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                using (MySqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        int maLienHe;
                        
                        MySqlCommand cmd = new MySqlCommand(@"
                            INSERT INTO LienHe (MaUser, HoTen, Email, SDT, DiaChi, NoiDung, LoaiNguoiGui) 
                            VALUES (@MaUser, @HoTen, @Email, @SDT, @DiaChi, @NoiDung, @Loai);
                            SELECT LAST_INSERT_ID();", con, transaction);
                        
                        cmd.Parameters.AddWithValue("@MaUser", maUser);
                        cmd.Parameters.AddWithValue("@HoTen", (object?)hoTen ?? "Khách hàng");
                        cmd.Parameters.AddWithValue("@Email", (object?)email ?? "");
                        cmd.Parameters.AddWithValue("@SDT", (object?)sdt ?? "");
                        cmd.Parameters.AddWithValue("@DiaChi", (object?)diaChi ?? "");
                        cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                        cmd.Parameters.AddWithValue("@Loai", loaiNguoiGui);
                        
                        maLienHe = Convert.ToInt32(cmd.ExecuteScalar());

                        if (!string.IsNullOrEmpty(duongDanTep))
                        {
                            MySqlCommand cmdFile = new MySqlCommand(@"
                                INSERT INTO LienHe_TepTin (MaLienHe, DuongDan, LoaiTep) 
                                VALUES (@MaLienHe, @DuongDan, @LoaiTep)", con, transaction);
                            
                            cmdFile.Parameters.AddWithValue("@MaLienHe", maLienHe);
                            cmdFile.Parameters.AddWithValue("@DuongDan", duongDanTep);
                            cmdFile.Parameters.AddWithValue("@LoaiTep", loaiTep ?? "image");
                            cmdFile.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}