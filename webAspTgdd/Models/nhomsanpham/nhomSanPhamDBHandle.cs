using System;
using System.Collections.Generic;
using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace webAspTgdd.Models.nhomsanpham
{
    public class nhomSanPhamDBHandle
    {
        private readonly string connectionString;

        public nhomSanPhamDBHandle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("KetNoiSQL")!;
        }

        private MySqlConnection Connection()
        {
            return new MySqlConnection(connectionString);
        }

        public List<nhomSanPhamModel> GetNhomSanPham()
        {
            List<nhomSanPhamModel> danhSach = new List<nhomSanPhamModel>();

            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT MaNhom, TenNhom, MoTa FROM NhomSanPham", con);
                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        danhSach.Add(new nhomSanPhamModel
                        {
                            MaNhom = Convert.ToInt32(dr["MaNhom"]),
                            TenNhom = Convert.ToString(dr["TenNhom"])!,
                            MoTa = dr["MoTa"] == DBNull.Value ? null : Convert.ToString(dr["MoTa"])
                        });
                    }
                }
            }
            return danhSach;
        }

        public nhomSanPhamModel? GetNhomById(int id)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT MaNhom, TenNhom, MoTa FROM NhomSanPham WHERE MaNhom = @MaNhom", con);
                cmd.Parameters.AddWithValue("@MaNhom", id);
                con.Open();

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new nhomSanPhamModel
                        {
                            MaNhom = Convert.ToInt32(dr["MaNhom"]),
                            TenNhom = Convert.ToString(dr["TenNhom"])!,
                            MoTa = dr["MoTa"] == DBNull.Value ? null : Convert.ToString(dr["MoTa"])
                        };
                    }
                }
            }
            return null;
        }

        public bool AddNhom(nhomSanPhamModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("INSERT INTO NhomSanPham (TenNhom, MoTa) VALUES (@TenNhom, @MoTa)", con);
                cmd.Parameters.AddWithValue("@TenNhom", model.TenNhom);
                cmd.Parameters.AddWithValue("@MoTa", (object?)model.MoTa ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateNhom(nhomSanPhamModel model)
        {
            using (MySqlConnection con = Connection())
            {
                MySqlCommand cmd = new MySqlCommand("UPDATE NhomSanPham SET TenNhom = @TenNhom, MoTa = @MoTa WHERE MaNhom = @MaNhom", con);
                cmd.Parameters.AddWithValue("@MaNhom", model.MaNhom);
                cmd.Parameters.AddWithValue("@TenNhom", model.TenNhom);
                cmd.Parameters.AddWithValue("@MoTa", (object?)model.MoTa ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteNhom(int id)
        {
            using (MySqlConnection con = Connection())
            {
                con.Open();
                using (MySqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Xóa sản phẩm thuộc nhóm này khỏi Chi tiết đơn hàng
                        MySqlCommand cmd1 = new MySqlCommand(@"
                            DELETE ctdh FROM ChiTietDonHang ctdh
                            INNER JOIN SanPham sp ON ctdh.MaSanPham = sp.MaSanPham
                            WHERE sp.MaNhom = @MaNhom", con, transaction);
                        cmd1.Parameters.AddWithValue("@MaNhom", id);
                        cmd1.ExecuteNonQuery();

                        // 2. Xóa sản phẩm thuộc nhóm này
                        MySqlCommand cmd2 = new MySqlCommand("DELETE FROM SanPham WHERE MaNhom = @MaNhom", con, transaction);
                        cmd2.Parameters.AddWithValue("@MaNhom", id);
                        cmd2.ExecuteNonQuery();

                        // 3. Xóa nhóm
                        MySqlCommand cmd3 = new MySqlCommand("DELETE FROM NhomSanPham WHERE MaNhom = @MaNhom", con, transaction);
                        cmd3.Parameters.AddWithValue("@MaNhom", id);
                        int rowsAffected = cmd3.ExecuteNonQuery();

                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}