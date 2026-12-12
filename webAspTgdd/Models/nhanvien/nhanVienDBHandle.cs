using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.nhanvien
{
    public class nhanVienDBHandle
    {
        private readonly string connectionString;

        public nhanVienDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        private MySqlConnection Connection()
        {
            return new MySqlConnection(connectionString);
        }

        public List<nhanVienModel> GetNhanVien()
        {
            List<nhanVienModel> danhSach = new List<nhanVienModel>();

            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT MaNhanVien, TenNhanVien, ChucVu, SoDienThoai, Email, DiaChi, NgaySinh, GioiTinh, Luong, Anh, CaLam FROM NhanVien", con);

                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        danhSach.Add(new nhanVienModel
                        {
                            MaNhanVien = Convert.ToInt32(dr["MaNhanVien"]),
                            TenNhanVien = Convert.ToString(dr["TenNhanVien"])!,
                            ChucVu = dr["ChucVu"] == DBNull.Value ? null : Convert.ToString(dr["ChucVu"]),
                            SoDienThoai = dr["SoDienThoai"] == DBNull.Value ? null : Convert.ToString(dr["SoDienThoai"]),
                            Email = dr["Email"] == DBNull.Value ? null : Convert.ToString(dr["Email"]),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : Convert.ToString(dr["DiaChi"]),
                            NgaySinh = dr["NgaySinh"] == DBNull.Value ? null : Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"] != DBNull.Value && Convert.ToBoolean(dr["GioiTinh"]),
                            Luong = dr["Luong"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Luong"]),
                            Anh = dr["Anh"] == DBNull.Value ? null : Convert.ToString(dr["Anh"]),
                            CaLam = dr["CaLam"] == DBNull.Value ? null : Convert.ToString(dr["CaLam"])
                        });
                    }
                }
            }

            return danhSach;
        }

        public nhanVienModel? GetNhanVienById(int id)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT MaNhanVien, TenNhanVien, ChucVu, SoDienThoai, Email, DiaChi, NgaySinh, GioiTinh, Luong, Anh, CaLam FROM NhanVien WHERE MaNhanVien = @MaNhanVien", con);

                cmd.Parameters.AddWithValue("@MaNhanVien", id);

                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new nhanVienModel
                        {
                            MaNhanVien = Convert.ToInt32(dr["MaNhanVien"]),
                            TenNhanVien = Convert.ToString(dr["TenNhanVien"])!,
                            ChucVu = dr["ChucVu"] == DBNull.Value ? null : Convert.ToString(dr["ChucVu"]),
                            SoDienThoai = dr["SoDienThoai"] == DBNull.Value ? null : Convert.ToString(dr["SoDienThoai"]),
                            Email = dr["Email"] == DBNull.Value ? null : Convert.ToString(dr["Email"]),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : Convert.ToString(dr["DiaChi"]),
                            NgaySinh = dr["NgaySinh"] == DBNull.Value ? null : Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"] != DBNull.Value && Convert.ToBoolean(dr["GioiTinh"]),
                            Luong = dr["Luong"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Luong"]),
                            Anh = dr["Anh"] == DBNull.Value ? null : Convert.ToString(dr["Anh"]),
                            CaLam = dr["CaLam"] == DBNull.Value ? null : Convert.ToString(dr["CaLam"])
                        };
                    }
                }
            }

            return null;
        }

        public bool AddNhanVien(nhanVienModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO NhanVien (TenNhanVien, ChucVu, SoDienThoai, Email, DiaChi, NgaySinh, GioiTinh, Luong, Anh, CaLam) " +
                    "VALUES (@TenNhanVien, @ChucVu, @SoDienThoai, @Email, @DiaChi, @NgaySinh, @GioiTinh, @Luong, @Anh, @CaLam)", con);

                cmd.Parameters.AddWithValue("@TenNhanVien", model.TenNhanVien);
                cmd.Parameters.AddWithValue("@ChucVu", (object?)model.ChucVu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDienThoai", (object?)model.SoDienThoai ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object?)model.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)model.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", model.GioiTinh);
                cmd.Parameters.AddWithValue("@Luong", model.Luong);
                cmd.Parameters.AddWithValue("@Anh", (object?)model.Anh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CaLam", (object?)model.CaLam ?? DBNull.Value);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateNhanVien(nhanVienModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE NhanVien SET TenNhanVien = @TenNhanVien, ChucVu = @ChucVu, SoDienThoai = @SoDienThoai, " +
                    "Email = @Email, DiaChi = @DiaChi, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, Luong = @Luong, Anh = @Anh, CaLam = @CaLam " +
                    "WHERE MaNhanVien = @MaNhanVien", con);

                cmd.Parameters.AddWithValue("@MaNhanVien", model.MaNhanVien);
                cmd.Parameters.AddWithValue("@TenNhanVien", model.TenNhanVien);
                cmd.Parameters.AddWithValue("@ChucVu", (object?)model.ChucVu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDienThoai", (object?)model.SoDienThoai ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object?)model.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)model.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", model.GioiTinh);
                cmd.Parameters.AddWithValue("@Luong", model.Luong);
                cmd.Parameters.AddWithValue("@Anh", (object?)model.Anh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CaLam", (object?)model.CaLam ?? DBNull.Value);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteNhanVien(int id)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien", con);

                cmd.Parameters.AddWithValue("@MaNhanVien", id);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}