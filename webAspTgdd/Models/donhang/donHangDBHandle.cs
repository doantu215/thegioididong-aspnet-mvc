using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.donhang;

public class donHangDBHandle
{
    private readonly string connectionString;

    public donHangDBHandle(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("KetNoiSQL")!;
    }

    public int TaoDonHang(donHangModel model)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();

            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    int maDonHang;

                    using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                    {
                        command.CommandText = @"INSERT INTO DonHang
                            (MaUser, NguoiNhan, Email, SoDienThoai, DiaChi, GhiChu,
                             PhuongThucThanhToan, TongTienSanPham, PhiVanChuyen,
                             TongThanhToan, TrangThai, NgayDat)
                            VALUES
                            (@MaUser, @NguoiNhan, @Email, @SoDienThoai, @DiaChi, @GhiChu,
                             @PhuongThucThanhToan, @TongTienSanPham, @PhiVanChuyen,
                             @TongThanhToan, @TrangThai, @NgayDat);
                            SELECT LAST_INSERT_ID();";

                        command.Parameters.AddWithValue("@MaUser", model.MaUser);
                        command.Parameters.AddWithValue("@NguoiNhan", model.NguoiNhan);
                        command.Parameters.AddWithValue("@Email", model.Email);
                        command.Parameters.AddWithValue("@SoDienThoai", model.SoDienThoai);
                        command.Parameters.AddWithValue("@DiaChi", model.DiaChi);
                        command.Parameters.AddWithValue("@GhiChu", (object?)model.GhiChu ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PhuongThucThanhToan", model.PhuongThucThanhToan);
                        command.Parameters.AddWithValue("@TongTienSanPham", model.TongTienSanPham);
                        command.Parameters.AddWithValue("@PhiVanChuyen", model.PhiVanChuyen);
                        command.Parameters.AddWithValue("@TongThanhToan", model.TongThanhToan);
                        command.Parameters.AddWithValue("@TrangThai", model.TrangThai);
                        command.Parameters.AddWithValue("@NgayDat", model.NgayDat);

                        maDonHang = Convert.ToInt32(command.ExecuteScalar());
                    }

                    foreach (var ct in model.ChiTiet)
                    {
                        using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                        {
                            command.CommandText = @"INSERT INTO ChiTietDonHang
                                (MaDonHang, MaSanPham, TenSanPham, Anh, DonGia, SoLuong)
                                VALUES
                                (@MaDonHang, @MaSanPham, @TenSanPham, @Anh, @DonGia, @SoLuong)";

                            command.Parameters.AddWithValue("@MaDonHang", maDonHang);
                            command.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
                            command.Parameters.AddWithValue("@TenSanPham", ct.TenSanPham);
                            command.Parameters.AddWithValue("@Anh", (object?)ct.Anh ?? DBNull.Value);
                            command.Parameters.AddWithValue("@DonGia", ct.DonGia);
                            command.Parameters.AddWithValue("@SoLuong", ct.SoLuong);

                            command.ExecuteNonQuery();
                        }

                        using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                        {
                            command.CommandText = @"UPDATE SanPham
                                SET SoLuong = SoLuong - @SoLuong
                                WHERE MaSanPham = @MaSanPham AND SoLuong >= @SoLuong";

                            command.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            command.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);

                            if (command.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }
                        }
                    }

                    transaction.Commit();
                    return maDonHang;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public List<donHangModel> GetDonHangByUser(int maUser)
    {
        List<donHangModel> danhSach = new List<donHangModel>();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        using (MySqlCommand command = new MySqlCommand("", connection))
        {
            command.CommandText = @"SELECT MaDonHang, MaUser, NguoiNhan, Email, SoDienThoai, DiaChi, GhiChu,
                PhuongThucThanhToan, TongTienSanPham, PhiVanChuyen, TongThanhToan, TrangThai, NgayDat
                FROM DonHang
                WHERE MaUser = @MaUser
                ORDER BY NgayDat DESC";

            command.Parameters.AddWithValue("@MaUser", maUser);

            connection.Open();

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    danhSach.Add(MapDonHang(reader));
                }
            }
        }

        return danhSach;
    }

    // HÀM MỚI: LẤY TẤT CẢ ĐƠN HÀNG (DÀNH CHO ADMIN)
    public List<donHangModel> GetAllDonHang()
    {
        List<donHangModel> danhSach = new List<donHangModel>();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        using (MySqlCommand command = new MySqlCommand("", connection))
        {
            command.CommandText = @"SELECT MaDonHang, MaUser, NguoiNhan, Email, SoDienThoai, DiaChi, GhiChu,
                PhuongThucThanhToan, TongTienSanPham, PhiVanChuyen, TongThanhToan, TrangThai, NgayDat
                FROM DonHang
                ORDER BY NgayDat DESC";

            connection.Open();

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    danhSach.Add(MapDonHang(reader));
                }
            }
        }

        return danhSach;
    }

    public donHangModel GetDonHangById(int maDonHang)
    {
        donHangModel model = new donHangModel();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();

            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"SELECT MaDonHang, MaUser, NguoiNhan, Email, SoDienThoai, DiaChi, GhiChu,
                    PhuongThucThanhToan, TongTienSanPham, PhiVanChuyen, TongThanhToan, TrangThai, NgayDat
                    FROM DonHang WHERE MaDonHang = @MaDonHang";

                command.Parameters.AddWithValue("@MaDonHang", maDonHang);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model = MapDonHang(reader);
                    }
                }
            }

            if (model.MaDonHang == 0) return model;

            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"SELECT MaChiTiet, MaDonHang, MaSanPham, TenSanPham, Anh, DonGia, SoLuong
                    FROM ChiTietDonHang WHERE MaDonHang = @MaDonHang";

                command.Parameters.AddWithValue("@MaDonHang", maDonHang);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.ChiTiet.Add(new chiTietDonHangModel
                        {
                            MaChiTiet = (int)reader["MaChiTiet"],
                            MaDonHang = (int)reader["MaDonHang"],
                            MaSanPham = (int)reader["MaSanPham"],
                            TenSanPham = reader["TenSanPham"].ToString()!,
                            Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString(),
                            DonGia = reader["DonGia"] == DBNull.Value ? 0 : (decimal)reader["DonGia"],
                            SoLuong = reader["SoLuong"] == DBNull.Value ? 0 : (int)reader["SoLuong"]
                        });
                    }
                }
            }
        }

        return model;
    }

    public bool CapNhatTrangThai(int maDonHang, string trangThai)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        using (MySqlCommand command = new MySqlCommand("", connection))
        {
            command.CommandText = "UPDATE DonHang SET TrangThai = @TrangThai WHERE MaDonHang = @MaDonHang";

            command.Parameters.AddWithValue("@TrangThai", trangThai);
            command.Parameters.AddWithValue("@MaDonHang", maDonHang);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }
    }

    public bool HuyDonHang(int maDonHang, int maUser)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();

            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                    {
                        command.CommandText = @"SELECT COUNT(*) FROM DonHang 
                            WHERE MaDonHang = @MaDonHang AND MaUser = @MaUser AND TrangThai = 'cho_xac_nhan'";
                        
                        command.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        command.Parameters.AddWithValue("@MaUser", maUser);

                        long count = (long)command.ExecuteScalar();
                        if (count == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                    {
                        command.CommandText = @"UPDATE SanPham sp
                            INNER JOIN ChiTietDonHang ct ON sp.MaSanPham = ct.MaSanPham
                            SET sp.SoLuong = sp.SoLuong + ct.SoLuong
                            WHERE ct.MaDonHang = @MaDonHang";

                        command.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        command.ExecuteNonQuery();
                    }

                    using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                    {
                        command.CommandText = "DELETE FROM ChiTietDonHang WHERE MaDonHang = @MaDonHang";
                        command.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        command.ExecuteNonQuery();
                    }

                    using (MySqlCommand command = new MySqlCommand("", connection, transaction))
                    {
                        command.CommandText = "DELETE FROM DonHang WHERE MaDonHang = @MaDonHang";
                        command.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        command.ExecuteNonQuery();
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

    private static donHangModel MapDonHang(MySqlDataReader reader)
    {
        return new donHangModel
        {
            MaDonHang = (int)reader["MaDonHang"],
            MaUser = (int)reader["MaUser"],
            NguoiNhan = reader["NguoiNhan"].ToString()!,
            Email = reader["Email"].ToString()!,
            SoDienThoai = reader["SoDienThoai"].ToString()!,
            DiaChi = reader["DiaChi"].ToString()!,
            GhiChu = reader["GhiChu"] == DBNull.Value ? null : reader["GhiChu"].ToString(),
            PhuongThucThanhToan = reader["PhuongThucThanhToan"].ToString()!,
            TongTienSanPham = reader["TongTienSanPham"] == DBNull.Value ? 0 : (decimal)reader["TongTienSanPham"],
            PhiVanChuyen = reader["PhiVanChuyen"] == DBNull.Value ? 0 : (decimal)reader["PhiVanChuyen"],
            TongThanhToan = reader["TongThanhToan"] == DBNull.Value ? 0 : (decimal)reader["TongThanhToan"],
            TrangThai = reader["TrangThai"].ToString()!,
            NgayDat = reader["NgayDat"] == DBNull.Value ? DateTime.Now : (DateTime)reader["NgayDat"]
        };
    }
}