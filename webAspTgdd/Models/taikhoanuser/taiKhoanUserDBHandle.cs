using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models
{
    public class taiKhoanUserDBHandle
    {
        private readonly string connectionString;

        public taiKhoanUserDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        private MySqlConnection Connection()
        {
            return new MySqlConnection(connectionString);
        }

        public taiKhoanUserModel? DangNhap(string tenDangNhap, string matKhau)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT MaUser, TenDangNhap, Email, MatKhau, SDT, DiaChi, HoTen FROM TaiKhoanUser " +
                    "WHERE (LOWER(TRIM(TenDangNhap)) = LOWER(TRIM(@TenDangNhap)) OR LOWER(TRIM(Email)) = LOWER(TRIM(@TenDangNhap))) " +
                    "AND MatKhau = @MatKhau", con);

                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new taiKhoanUserModel
                        {
                            MaUser = Convert.ToInt32(dr["MaUser"]),
                            TenDangNhap = Convert.ToString(dr["TenDangNhap"])!,
                            Email = Convert.ToString(dr["Email"])!,
                            MatKhau = Convert.ToString(dr["MatKhau"])!,
                            SDT = dr["SDT"] == DBNull.Value ? null : Convert.ToString(dr["SDT"]),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : Convert.ToString(dr["DiaChi"]),
                            HoTen = dr["HoTen"] == DBNull.Value ? null : Convert.ToString(dr["HoTen"])
                        };
                    }
                }
            }
            return null;
        }

        // 1. Kiểm tra Tên đăng nhập tồn tại (Dùng cho Đăng ký)
        public bool KiemTraTonTai(string tenDangNhap)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM TaiKhoanUser WHERE LOWER(TRIM(TenDangNhap)) = LOWER(TRIM(@TenDangNhap))", con);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                con.Open();
                return (long)cmd.ExecuteScalar()! > 0;
            }
        }

        // 2. Kiểm tra Email tồn tại (Dùng cho Đăng ký)
        public bool KiemTraEmailTonTai(string email)
        {
            using (MySqlConnection conn = Connection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM TaiKhoanUser WHERE LOWER(TRIM(Email)) = LOWER(TRIM(@Email))";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // 3. Kiểm tra Số điện thoại tồn tại (Dùng cho Đăng ký)
        public bool KiemTraSDTTonTai(string sdt)
        {
            using (MySqlConnection conn = Connection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM TaiKhoanUser WHERE LOWER(TRIM(SDT)) = LOWER(TRIM(@SDT))";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // 4. Kiểm tra Email tồn tại (Dùng cho Cập nhật - loại trừ MaUser hiện tại)
        public bool KiemTraEmailTonTai(string email, int maUserHienTai)
        {
            using (MySqlConnection conn = Connection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM TaiKhoanUser WHERE LOWER(TRIM(Email)) = LOWER(TRIM(@Email)) AND MaUser != @MaUser";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@MaUser", maUserHienTai);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // 5. Kiểm tra SĐT tồn tại (Dùng cho Cập nhật - loại trừ MaUser hiện tại)
        public bool KiemTraSDTTonTai(string sdt, int maUserHienTai)
        {
            using (MySqlConnection conn = Connection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM TaiKhoanUser WHERE LOWER(TRIM(SDT)) = LOWER(TRIM(@SDT)) AND MaUser != @MaUser";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@MaUser", maUserHienTai);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public bool DangKy(taiKhoanUserModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO TaiKhoanUser (TenDangNhap, Email, MatKhau, HoTen) VALUES (@TenDangNhap, @Email, @MatKhau, @HoTen)", con);

                cmd.Parameters.AddWithValue("@TenDangNhap", model.TenDangNhap);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@MatKhau", model.MatKhau);
                cmd.Parameters.AddWithValue("@HoTen", (object?)model.HoTen ?? DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public taiKhoanUserModel? GetById(int id)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT MaUser, TenDangNhap, Email, MatKhau, SDT, DiaChi, HoTen FROM TaiKhoanUser WHERE MaUser = @MaUser", con);

                cmd.Parameters.AddWithValue("@MaUser", id);
                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new taiKhoanUserModel
                        {
                            MaUser = Convert.ToInt32(dr["MaUser"]),
                            TenDangNhap = Convert.ToString(dr["TenDangNhap"])!,
                            Email = Convert.ToString(dr["Email"])!,
                            MatKhau = Convert.ToString(dr["MatKhau"])!,
                            SDT = dr["SDT"] == DBNull.Value ? null : Convert.ToString(dr["SDT"]),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : Convert.ToString(dr["DiaChi"]),
                            HoTen = dr["HoTen"] == DBNull.Value ? null : Convert.ToString(dr["HoTen"])
                        };
                    }
                }
            }
            return null;
        }

        public bool CapNhatThongTin(taiKhoanUserModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE TaiKhoanUser SET TenDangNhap = @TenDangNhap, HoTen = @HoTen, Email = @Email, SDT = @SDT, DiaChi = @DiaChi WHERE MaUser = @MaUser", con);

                cmd.Parameters.AddWithValue("@MaUser", model.MaUser);
                cmd.Parameters.AddWithValue("@TenDangNhap", model.TenDangNhap);
                cmd.Parameters.AddWithValue("@HoTen", (object?)model.HoTen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@SDT", (object?)model.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object?)model.DiaChi ?? DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DoiMatKhau(int maUser, string matKhauCu, string matKhauMoi)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE TaiKhoanUser SET MatKhau = @MatKhauMoi WHERE MaUser = @MaUser AND MatKhau = @MatKhauCu", con);

                cmd.Parameters.AddWithValue("@MaUser", maUser);
                cmd.Parameters.AddWithValue("@MatKhauCu", matKhauCu);
                cmd.Parameters.AddWithValue("@MatKhauMoi", matKhauMoi);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<taiKhoanUserModel> GetAll()
        {
            List<taiKhoanUserModel> list = new List<taiKhoanUserModel>();
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT MaUser, TenDangNhap, Email, MatKhau, SDT, DiaChi, HoTen FROM TaiKhoanUser ORDER BY MaUser DESC", con);
                con.Open();
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new taiKhoanUserModel
                        {
                            MaUser = Convert.ToInt32(dr["MaUser"]),
                            TenDangNhap = Convert.ToString(dr["TenDangNhap"])!,
                            Email = Convert.ToString(dr["Email"])!,
                            MatKhau = Convert.ToString(dr["MatKhau"])!,
                            SDT = dr["SDT"] == DBNull.Value ? null : Convert.ToString(dr["SDT"]),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : Convert.ToString(dr["DiaChi"]),
                            HoTen = dr["HoTen"] == DBNull.Value ? null : Convert.ToString(dr["HoTen"])
                        });
                    }
                }
            }
            return list;
        }
    }
}