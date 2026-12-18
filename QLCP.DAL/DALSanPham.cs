using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALSanPham : DBConnection
    {
        private DTOSanPham DocSanPham(SqlDataReader reader)
        {
            return new DTOSanPham
            {
                MaSanPham = reader["MaSanPham"].ToString(),
                TenSanPham = reader["TenSanPham"].ToString(),
                DonViTinh = "",
                GiaBan = Convert.ToInt32(reader["DonGia"]),
                MoTa = reader["MoTa"] == DBNull.Value ? "" : reader["MoTa"].ToString(),
                TrangThai = reader["TrangThai"].ToString(),
                MaLoai = reader["MaLoai"].ToString()
            };
        }

        public List<DTOSanPham> loadSanPham()
        {
            List<DTOSanPham> ds = new List<DTOSanPham>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MaSanPham, TenSanPham, DonGia, MoTa, TrangThai, MaLoai FROM SanPham ORDER BY MaSanPham", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ds.Add(DocSanPham(reader));
                    }
                }
                return ds;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public List<DTOSanPham> timSanPham(string tuKhoa)
        {
            return timVaLocSanPham(tuKhoa, "", false);
        }

        public List<DTOSanPham> locSanPham(string maLoai)
        {
            return timVaLocSanPham("", maLoai, false);
        }

        public List<DTOSanPham> timVaLocSanPham(string tuKhoa, string maLoai, bool chiDangKinhDoanh = true)
        {
            List<DTOSanPham> ds = new List<DTOSanPham>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string tk = (tuKhoa ?? "").Trim();
                string ml = (maLoai ?? "").Trim();
                string sql = @"SELECT MaSanPham, TenSanPham, DonGia, MoTa, TrangThai, MaLoai
                               FROM SanPham
                               WHERE (@chiDangBan = 0 OR TrangThai = N'Đang kinh doanh')
                                 AND (@maLoai = '' OR MaLoai = @maLoai)
                                 AND (@tuKhoa = '' OR MaSanPham LIKE @kw OR TenSanPham LIKE @kw)
                               ORDER BY MaSanPham";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@chiDangBan", chiDangKinhDoanh ? 1 : 0);
                    cmd.Parameters.AddWithValue("@maLoai", ml);
                    cmd.Parameters.AddWithValue("@tuKhoa", tk);
                    cmd.Parameters.AddWithValue("@kw", "%" + tk + "%");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ds.Add(DocSanPham(reader));
                        }
                    }
                }
                return ds;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool themSanPham(DTOSanPham sp)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO SanPham (MaSanPham, TenSanPham, DonGia, MoTa, TrangThai, MaLoai) " +
                    "VALUES (@MaSanPham, @TenSanPham, @DonGia, @MoTa, @TrangThai, @MaLoai)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaSanPham", sp.MaSanPham);
                    cmd.Parameters.AddWithValue("@TenSanPham", sp.TenSanPham);
                    cmd.Parameters.AddWithValue("@DonGia", sp.GiaBan);
                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(sp.MoTa) ? (object)DBNull.Value : sp.MoTa.Trim());
                    cmd.Parameters.AddWithValue("@TrangThai", string.IsNullOrWhiteSpace(sp.TrangThai) ? "Đang kinh doanh" : sp.TrangThai);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool suaSanPham(DTOSanPham sp)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE SanPham SET TenSanPham=@TenSanPham, DonGia=@DonGia, MoTa=@MoTa, TrangThai=@TrangThai, MaLoai=@MaLoai " +
                    "WHERE MaSanPham=@MaSanPham", conn))
                {
                    cmd.Parameters.AddWithValue("@MaSanPham", sp.MaSanPham);
                    cmd.Parameters.AddWithValue("@TenSanPham", sp.TenSanPham);
                    cmd.Parameters.AddWithValue("@DonGia", sp.GiaBan);
                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(sp.MoTa) ? (object)DBNull.Value : sp.MoTa.Trim());
                    cmd.Parameters.AddWithValue("@TrangThai", string.IsNullOrWhiteSpace(sp.TrangThai) ? "Đang kinh doanh" : sp.TrangThai);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool xoaSanPham(string maSanPham)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM SanPham WHERE MaSanPham=@MaSanPham", conn))
                {
                    cmd.Parameters.AddWithValue("@MaSanPham", maSanPham);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}