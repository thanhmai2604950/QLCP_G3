using QLCP.DTO;
using System;
using System.Data;
using System.Data.SqlClient; // Đổi thành Microsoft.Data.SqlClient nếu DBConnection.cs dùng loại đó

namespace QLCP.DAL
{
    public class DALDangNhap : DBConnection
    {
        // Lấy thông tin tài khoản theo tên đăng nhập (LEFT JOIN NhanVien để lấy thêm HoTen)
        public DTOTaiKhoan layTaiKhoanTheoTenDangNhap(string tenDangNhap)
        {
            DTOTaiKhoan tk = null;

            string sql = @"
                SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.MatKhau, tk.VaiTro,
                       tk.TrangThai, tk.MaNhanVien, nv.HoTen
                FROM TaiKhoan tk
                LEFT JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                WHERE tk.TenDangNhap = @TenDangNhap";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tk = new DTOTaiKhoan
                            {
                                MaTaiKhoan = reader["MaTaiKhoan"].ToString(),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                MatKhau = reader["MatKhau"].ToString(),
                                VaiTro = reader["VaiTro"].ToString(),
                                TrangThai = reader["TrangThai"].ToString(),
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                HoTen = reader["HoTen"] == DBNull.Value ? "" : reader["HoTen"].ToString()
                            };
                        }
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return tk;
        }
    }
}

