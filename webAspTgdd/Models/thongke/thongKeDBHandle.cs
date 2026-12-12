using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.thongke
{
    public class thongKeDBHandle
    {
        private readonly string connectionString;

        public thongKeDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        public List<dynamic> GetThongKeSanPham()
        {
            List<dynamic> danhSach = new List<dynamic>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("", connection))
            {
                command.CommandText = @"
                    SELECT 
                        sp.MaSanPham, 
                        sp.TenSanPham, 
                        sp.Anh,
                        sp.DonGia AS GiaBan,
                        sp.SoLuong AS TonKho,
                        IFNULL((SELECT SUM(ct.SoLuong) 
                                FROM ChiTietDonHang ct 
                                INNER JOIN DonHang dh ON ct.MaDonHang = dh.MaDonHang 
                                WHERE ct.MaSanPham = sp.MaSanPham AND dh.TrangThai != 'da_huy'), 0) AS DaBan
                    FROM SanPham sp
                    ORDER BY DaBan DESC";

                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int tonKho = reader["TonKho"] == DBNull.Value ? 0 : (int)reader["TonKho"];
                        int daBan = reader["DaBan"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DaBan"]);
                        int daNhap = tonKho + daBan;
                        
                        decimal giaBan = reader["GiaBan"] == DBNull.Value ? 0 : (decimal)reader["GiaBan"];
                        decimal giaNhap = giaBan * 0.7m; 
                        decimal doanhThu = daBan * giaBan;

                        danhSach.Add(new
                        {
                            MaSanPham = (int)reader["MaSanPham"],
                            TenSanPham = reader["TenSanPham"].ToString(),
                            Anh = reader["Anh"] == DBNull.Value ? null : reader["Anh"].ToString(),
                            GiaNhap = giaNhap,
                            GiaBan = giaBan,
                            DaNhap = daNhap,
                            DaBan = daBan,
                            TonKho = tonKho,
                            DoanhThu = doanhThu
                        });
                    }
                }
            }
            return danhSach;
        }

        public dynamic GetTongQuanThongKe()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                
                decimal tongDoanhThu = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(TongThanhToan), 0) FROM DonHang WHERE TrangThai = 'da_giao'", connection))
                    tongDoanhThu = Convert.ToDecimal(cmd.ExecuteScalar());

                int tongDonHang = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM DonHang", connection))
                    tongDonHang = Convert.ToInt32(cmd.ExecuteScalar());

                int tongKhachHang = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM TaiKhoanUser", connection))
                    tongKhachHang = Convert.ToInt32(cmd.ExecuteScalar());

                int tongSanPham = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM SanPham", connection))
                    tongSanPham = Convert.ToInt32(cmd.ExecuteScalar());

                return new
                {
                    TongDoanhThu = tongDoanhThu,
                    TongDonHang = tongDonHang,
                    TongKhachHang = tongKhachHang,
                    TongSanPham = tongSanPham
                };
            }
        }
    }
}