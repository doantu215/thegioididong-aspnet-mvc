using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;
using webAspTgdd.Models.nhomsanpham;

namespace webAspTgdd.Models.sanpham
{
    public class sanPhamDBHandle
    {
        private readonly string connectionString;

        public sanPhamDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        public List<sanPhamModel> GetSanPham()
        {
            List<sanPhamModel> danhSach = new List<sanPhamModel>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"SELECT sp.MaSanPham, sp.TenSanPham,
                    sp.SoLuong, sp.DonGia, sp.Anh, sp.MoTa, sp.LaHot,
                    sp.MaNhom, nh.TenNhom
                    FROM SanPham sp
                    INNER JOIN NhomSanPham nh ON sp.MaNhom = nh.MaNhom
                    ORDER BY sp.MaSanPham DESC";

                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sanPhamModel model = new sanPhamModel();

                        model.MaSanPham = (int)reader["MaSanPham"];
                        model.TenSanPham = reader["TenSanPham"].ToString()!;
                        model.SoLuong = reader["SoLuong"] == DBNull.Value ? 0 : (int)reader["SoLuong"];
                        model.DonGia = reader["DonGia"] == DBNull.Value ? 0 : (decimal)reader["DonGia"];
                        model.Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString();
                        model.MoTa = reader["MoTa"] == DBNull.Value ? null : reader["MoTa"].ToString();
                        model.LaHot = reader["LaHot"] != DBNull.Value && Convert.ToBoolean(reader["LaHot"]);
                        model.MaNhom = (int)reader["MaNhom"];
                        model.TenNhom = reader["TenNhom"].ToString()!;

                        danhSach.Add(model);
                    }
                }
            }

            return danhSach;
        }

        public sanPhamModel GetSanPhamById(int id)
        {
            sanPhamModel model = new sanPhamModel();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"SELECT sp.MaSanPham, sp.TenSanPham, sp.SoLuong, sp.DonGia, 
                    sp.Anh, sp.MoTa, sp.LaHot, sp.MaNhom, nh.TenNhom
                    FROM SanPham sp
                    INNER JOIN NhomSanPham nh ON sp.MaNhom = nh.MaNhom
                    WHERE sp.MaSanPham = @MaSanPham";

                command.Parameters.AddWithValue("@MaSanPham", id);
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.MaSanPham = (int)reader["MaSanPham"];
                        model.TenSanPham = reader["TenSanPham"].ToString()!;
                        model.SoLuong = reader["SoLuong"] == DBNull.Value ? 0 : (int)reader["SoLuong"];
                        model.DonGia = reader["DonGia"] == DBNull.Value ? 0 : (decimal)reader["DonGia"];
                        model.Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString();
                        model.MoTa = reader["MoTa"] == DBNull.Value ? null : reader["MoTa"].ToString();
                        model.LaHot = reader["LaHot"] != DBNull.Value && Convert.ToBoolean(reader["LaHot"]);
                        model.MaNhom = (int)reader["MaNhom"];
                        model.TenNhom = reader["TenNhom"].ToString()!;
                    }
                }
            }

            return model;
        }

        public List<nhomSanPhamModel> GetDanhSachNhom()
        {
            List<nhomSanPhamModel> danhSach = new List<nhomSanPhamModel>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = "SELECT MaNhom, TenNhom, MoTa FROM NhomSanPham ORDER BY TenNhom";

                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        nhomSanPhamModel model = new nhomSanPhamModel();

                        model.MaNhom = (int)reader["MaNhom"];
                        model.TenNhom = reader["TenNhom"].ToString()!;
                        model.MoTa = reader["MoTa"] == DBNull.Value ? null : reader["MoTa"].ToString();

                        danhSach.Add(model);
                    }
                }
            }

            return danhSach;
        }

        public bool NhomTonTai(int maNhom)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = "SELECT COUNT(*) FROM NhomSanPham WHERE MaNhom = @MaNhom";
                command.Parameters.AddWithValue("@MaNhom", maNhom);

                connection.Open();

                return (long)command.ExecuteScalar()! > 0;
            }
        }

        public bool AddSanPham(sanPhamModel model)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"INSERT INTO SanPham
                    (TenSanPham, SoLuong, DonGia, Anh, MoTa, LaHot, MaNhom)
                    VALUES (@TenSanPham, @SoLuong, @DonGia, @Anh, @MoTa, @LaHot, @MaNhom)";

                ThemThamSo(command, model);

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateSanPham(sanPhamModel model)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"UPDATE SanPham
                    SET TenSanPham = @TenSanPham,
                        SoLuong = @SoLuong,
                        DonGia = @DonGia,
                        Anh = COALESCE(@Anh, Anh),
                        MoTa = @MoTa,
                        LaHot = @LaHot,
                        MaNhom = @MaNhom
                    WHERE MaSanPham = @MaSanPham";

                ThemThamSo(command, model);
                command.Parameters.AddWithValue("@MaSanPham", model.MaSanPham);

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteSanPham(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand cmd = new MySqlCommand("DELETE FROM ChiTietDonHang WHERE MaSanPham = @MaSanPham", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaSanPham", id);
                            cmd.ExecuteNonQuery();
                        }

                        using (MySqlCommand cmd = new MySqlCommand("DELETE FROM SanPham WHERE MaSanPham = @MaSanPham", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaSanPham", id);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            
                            transaction.Commit();
                            return rowsAffected > 0;
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void ThemThamSo(MySqlCommand command, sanPhamModel model)
        {
            command.Parameters.AddWithValue("@TenSanPham", model.TenSanPham);
            command.Parameters.AddWithValue("@SoLuong", model.SoLuong);
            command.Parameters.AddWithValue("@DonGia", model.DonGia);
            command.Parameters.AddWithValue("@Anh", (object?)model.Anh ?? DBNull.Value);
            command.Parameters.AddWithValue("@MoTa", (object?)model.MoTa ?? DBNull.Value);
            command.Parameters.AddWithValue("@LaHot", model.LaHot);
            command.Parameters.AddWithValue("@MaNhom", model.MaNhom);
        }

        public int GetTonKhoThucTe(int maSanPham)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("SELECT SoLuong FROM SanPham WHERE MaSanPham = @MaSanPham", connection))
            {
                command.Parameters.AddWithValue("@MaSanPham", maSanPham);
                connection.Open();
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}