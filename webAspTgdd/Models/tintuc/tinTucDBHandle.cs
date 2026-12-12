using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.tintuc
{
    public class tinTucDBHandle
    {
        private readonly string connectionString;

        public tinTucDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        // 1. Lấy danh sách tất cả tin tức
        public List<tinTucModel> GetAll()
        {
            List<tinTucModel> danhSach = new List<tinTucModel>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"SELECT MaTinTuc, TieuDe, NoiDung, Anh, NgayDang, TrangThai 
                                        FROM TinTuc 
                                        ORDER BY NgayDang DESC";
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new tinTucModel
                        {
                            MaTinTuc = (int)reader["MaTinTuc"],
                            TieuDe = reader["TieuDe"].ToString()!,
                            NoiDung = reader["NoiDung"].ToString()!,
                            Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString(),
                            NgayDang = (DateTime)reader["NgayDang"],
                            TrangThai = reader["TrangThai"].ToString()!
                        });
                    }
                }
            }
            return danhSach;
        }

        // 2. Lấy tin tức theo ID
        public tinTucModel? GetById(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("SELECT * FROM TinTuc WHERE MaTinTuc = @MaTinTuc", connection))
            {
                command.Parameters.AddWithValue("@MaTinTuc", id);
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new tinTucModel
                        {
                            MaTinTuc = (int)reader["MaTinTuc"],
                            TieuDe = reader["TieuDe"].ToString()!,
                            NoiDung = reader["NoiDung"].ToString()!,
                            Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString(),
                            NgayDang = (DateTime)reader["NgayDang"],
                            TrangThai = reader["TrangThai"].ToString()!
                        };
                    }
                }
            }
            return null;
        }

        // 3. Thêm tin tức mới
        public bool Add(tinTucModel model)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"INSERT INTO TinTuc (TieuDe, NoiDung, Anh, NgayDang, TrangThai) 
                                        VALUES (@TieuDe, @NoiDung, @Anh, @NgayDang, @TrangThai)";
                
                command.Parameters.AddWithValue("@TieuDe", model.TieuDe);
                command.Parameters.AddWithValue("@NoiDung", model.NoiDung);
                command.Parameters.AddWithValue("@Anh", (object?)model.Anh ?? DBNull.Value);
                command.Parameters.AddWithValue("@NgayDang", model.NgayDang);
                command.Parameters.AddWithValue("@TrangThai", model.TrangThai);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // 4. Cập nhật tin tức
        public bool Update(tinTucModel model)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"UPDATE TinTuc 
                                        SET TieuDe = @TieuDe, 
                                            NoiDung = @NoiDung, 
                                            Anh = COALESCE(@Anh, Anh), 
                                            NgayDang = @NgayDang, 
                                            TrangThai = @TrangThai 
                                        WHERE MaTinTuc = @MaTinTuc";
                
                command.Parameters.AddWithValue("@TieuDe", model.TieuDe);
                command.Parameters.AddWithValue("@NoiDung", model.NoiDung);
                command.Parameters.AddWithValue("@Anh", (object?)model.Anh ?? DBNull.Value);
                command.Parameters.AddWithValue("@NgayDang", model.NgayDang);
                command.Parameters.AddWithValue("@TrangThai", model.TrangThai);
                command.Parameters.AddWithValue("@MaTinTuc", model.MaTinTuc);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // 5. Xóa tin tức
        public bool Delete(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("DELETE FROM TinTuc WHERE MaTinTuc = @MaTinTuc", connection))
            {
                command.Parameters.AddWithValue("@MaTinTuc", id);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}