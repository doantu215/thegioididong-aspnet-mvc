using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.lienhe
{
    public class lienHeDBHandle
    {
        private readonly string connectionString;

        public lienHeDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        public bool Add(lienHeModel model, List<tepTinModel> danhSachTep)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int maLienHe;
                        using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                        {
                            command.CommandText = @"INSERT INTO LienHe (MaUser, HoTen, Email, SDT, DiaChi, NoiDung, LoaiNguoiGui) 
                                                    VALUES (@MaUser, @HoTen, @Email, @SDT, @DiaChi, @NoiDung, @LoaiNguoiGui);
                                                    SELECT LAST_INSERT_ID();";
                            command.Parameters.AddWithValue("@MaUser", (object?)model.MaUser ?? DBNull.Value);
                            command.Parameters.AddWithValue("@HoTen", model.HoTen);
                            command.Parameters.AddWithValue("@Email", model.Email);
                            command.Parameters.AddWithValue("@SDT", model.SDT);
                            command.Parameters.AddWithValue("@DiaChi", (object?)model.DiaChi ?? DBNull.Value);
                            command.Parameters.AddWithValue("@NoiDung", model.NoiDung);
                            command.Parameters.AddWithValue("@LoaiNguoiGui", model.LaNhanVien ? "admin" : "user"); 
                            
                            maLienHe = Convert.ToInt32(command.ExecuteScalar());
                        }

                        foreach (var tep in danhSachTep)
                        {
                            using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                            {
                                command.CommandText = @"INSERT INTO LienHe_TepTin (MaLienHe, DuongDan, LoaiTep) 
                                                        VALUES (@MaLienHe, @DuongDan, @LoaiTep)";
                                command.Parameters.AddWithValue("@MaLienHe", maLienHe);
                                command.Parameters.AddWithValue("@DuongDan", tep.DuongDan);
                                command.Parameters.AddWithValue("@LoaiTep", tep.LoaiTep);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<lienHeModel> GetAll()
        {
            List<lienHeModel> danhSach = new List<lienHeModel>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // SỬA TẠI ĐÂY: JOIN trực tiếp với bảng NhanVien bằng tên
                string sql = @"
                    SELECT l.*, 
                           nv.TenNhanVien AS TenNhanVienGoc,
                           CASE WHEN nv.MaNhanVien IS NOT NULL THEN 1 ELSE 0 END AS LaNhanVien
                    FROM LienHe l
                    LEFT JOIN NhanVien nv ON l.HoTen = nv.TenNhanVien
                    ORDER BY l.NgayGui DESC";

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new lienHeModel
                        {
                            MaLienHe = (int)reader["MaLienHe"],
                            MaUser = reader["MaUser"] == DBNull.Value ? null : (int?)reader["MaUser"],
                            
                            // Nếu tìm thấy trong bảng NhanVien thì lấy tên từ đó, không thì lấy tên gốc
                            HoTen = reader["TenNhanVienGoc"] != DBNull.Value ? reader["TenNhanVienGoc"].ToString()! : reader["HoTen"].ToString()!,
                            
                            Email = reader["Email"].ToString()!,
                            SDT = reader["SDT"].ToString()!,
                            DiaChi = reader["DiaChi"] == DBNull.Value ? null : reader["DiaChi"].ToString(),
                            NoiDung = reader["NoiDung"].ToString()!,
                            NgayGui = (DateTime)reader["NgayGui"],
                            TrangThai = reader["TrangThai"].ToString()!,
                            
                            // Đọc kết quả từ câu JOIN ở trên
                            LaNhanVien = Convert.ToInt32(reader["LaNhanVien"]) == 1 
                        });
                    }
                }

                // Lấy toàn bộ tệp đính kèm trong 1 câu query duy nhất (tránh lỗi N+1 query làm chậm trang)
                var map = new Dictionary<int, lienHeModel>();
                foreach (var item in danhSach)
                {
                    map[item.MaLienHe] = item;
                }

                using (MySqlCommand command = new MySqlCommand("SELECT MaTepTin, MaLienHe, DuongDan, LoaiTep FROM LienHe_TepTin", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int maLh = (int)reader["MaLienHe"];
                        if (map.TryGetValue(maLh, out var item))
                        {
                            item.DanhSachTep.Add(new tepTinModel
                            {
                                MaTepTin = (int)reader["MaTepTin"],
                                MaLienHe = maLh,
                                DuongDan = reader["DuongDan"].ToString()!,
                                LoaiTep = reader["LoaiTep"].ToString()!
                            });
                        }
                    }
                }
            }
            return danhSach;
        }

        public bool CapNhatTrangThai(int maLienHe, string trangThai)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("UPDATE LienHe SET TrangThai = @TrangThai WHERE MaLienHe = @MaLienHe", connection))
            {
                command.Parameters.AddWithValue("@TrangThai", trangThai);
                command.Parameters.AddWithValue("@MaLienHe", maLienHe);
                
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}