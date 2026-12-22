using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; // Đổi thành Microsoft.Data.SqlClient nếu DBConnection.cs dùng loại đó

namespace QLCP.DAL
{
    public class DALTaiKhoan : DBConnection
    {
        // 1. Lấy toàn bộ danh sách tài khoản (JOIN NhanVien lấy HoTen, KHÔNG lấy MatKhau)
        public List<DTOTaiKhoan> loadTaiKhoan()
        {
            List<DTOTaiKhoan> ds = new List<DTOTaiKhoan>();
            string sql = @"
                SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai,
                       tk.MaNhanVien, nv.HoTen
                FROM TaiKhoan tk
                LEFT JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                ORDER BY tk.MaTaiKhoan ASC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DTOTaiKhoan tk = new DTOTaiKhoan();
                        tk.MaTaiKhoan = reader["MaTaiKhoan"].ToString();
                        tk.TenDangNhap = reader["TenDangNhap"].ToString();
                        tk.MatKhau = "";
                        tk.VaiTro = reader["VaiTro"].ToString();
                        tk.TrangThai = reader["TrangThai"].ToString();
                        tk.MaNhanVien = reader["MaNhanVien"].ToString();
                        tk.HoTen = reader["HoTen"] == DBNull.Value ? "" : reader["HoTen"].ToString();
                        ds.Add(tk);
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return ds;
        }

        // 2. Tìm kiếm theo tên đăng nhập, họ tên, mã tài khoản hoặc vai trò
        public List<DTOTaiKhoan> timTaiKhoan(string tuKhoa)
        {
            List<DTOTaiKhoan> ds = new List<DTOTaiKhoan>();
            string sql = @"
                SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai,
                       tk.MaNhanVien, nv.HoTen
                FROM TaiKhoan tk
                LEFT JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                WHERE tk.TenDangNhap LIKE @TuKhoa
                   OR nv.HoTen LIKE @TuKhoa
                   OR tk.MaTaiKhoan LIKE @TuKhoa
                   OR tk.VaiTro LIKE @TuKhoa
                ORDER BY tk.MaTaiKhoan ASC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DTOTaiKhoan tk = new DTOTaiKhoan();
                            tk.MaTaiKhoan = reader["MaTaiKhoan"].ToString();
                            tk.TenDangNhap = reader["TenDangNhap"].ToString();
                            tk.MatKhau = "";
                            tk.VaiTro = reader["VaiTro"].ToString();
                            tk.TrangThai = reader["TrangThai"].ToString();
                            tk.MaNhanVien = reader["MaNhanVien"].ToString();
                            tk.HoTen = reader["HoTen"] == DBNull.Value ? "" : reader["HoTen"].ToString();
                            ds.Add(tk);
                        }
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return ds;
        }

        // 3. Lấy danh sách nhân viên chưa có tài khoản (đổ ComboBox khi Tạo tài khoản)
        public DataTable loadNhanVienChuaCoTaiKhoan()
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT nv.MaNhanVien, nv.HoTen,
                       (nv.MaNhanVien + N' - ' + nv.HoTen) AS HienThi
                FROM NhanVien nv
                WHERE NOT EXISTS (
                    SELECT 1 FROM TaiKhoan tk WHERE tk.MaNhanVien = nv.MaNhanVien
                )
                ORDER BY nv.MaNhanVien ASC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return dt;
        }

        // 4. Lấy thông tin 1 tài khoản theo mã
        public DTOTaiKhoan layTaiKhoanTheoMa(string maTaiKhoan)
        {
            DTOTaiKhoan tk = null;
            string sql = @"
                SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai,
                       tk.MaNhanVien, nv.HoTen
                FROM TaiKhoan tk
                LEFT JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                WHERE tk.MaTaiKhoan = @MaTaiKhoan";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tk = new DTOTaiKhoan();
                            tk.MaTaiKhoan = reader["MaTaiKhoan"].ToString();
                            tk.TenDangNhap = reader["TenDangNhap"].ToString();
                            tk.MatKhau = "";
                            tk.VaiTro = reader["VaiTro"].ToString();
                            tk.TrangThai = reader["TrangThai"].ToString();
                            tk.MaNhanVien = reader["MaNhanVien"].ToString();
                            tk.HoTen = reader["HoTen"] == DBNull.Value ? "" : reader["HoTen"].ToString();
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

        // 5. Lấy mã tài khoản lớn nhất hiện có để tự sinh mã mới (VD: TK008 -> TK009)
        public string layMaTaiKhoanLonNhat()
        {
            string sql = @"
                SELECT TOP 1 MaTaiKhoan
                FROM TaiKhoan
                WHERE MaTaiKhoan LIKE 'TK%'
                ORDER BY LEN(MaTaiKhoan) DESC, MaTaiKhoan DESC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    object ketQua = cmd.ExecuteScalar();
                    return ketQua == null || ketQua == DBNull.Value ? null : ketQua.ToString();
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 6. Kiểm tra tên đăng nhập đã tồn tại chưa (ràng buộc UNIQUE)
        public bool tonTaiTenDangNhap(string tenDangNhap)
        {
            string sql = "SELECT COUNT(1) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 7. Kiểm tra nhân viên đã có tài khoản chưa (ràng buộc UNIQUE trên MaNhanVien)
        public bool tonTaiMaNhanVien(string maNhanVien)
        {
            string sql = "SELECT COUNT(1) FROM TaiKhoan WHERE MaNhanVien = @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 8. Thêm tài khoản mới vào bảng TaiKhoan
        public bool taoTaiKhoan(DTOTaiKhoan tk)
        {
            string sql = @"
                INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, VaiTro, TrangThai, MaNhanVien)
                VALUES (@MaTaiKhoan, @TenDangNhap, @MatKhau, @VaiTro, @TrangThai, @MaNhanVien)";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", tk.MaTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
                    cmd.Parameters.AddWithValue("@MaNhanVien", tk.MaNhanVien);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 9. Cập nhật trạng thái ('Đang hoạt động' hoặc 'Đã khóa')
        public bool capNhatTrangThai(string maTaiKhoan, string trangThaiMoi)
        {
            string sql = "UPDATE TaiKhoan SET TrangThai = @TrangThai WHERE MaTaiKhoan = @MaTaiKhoan";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 10. Cập nhật mật khẩu đã băm SHA-256
        public bool capNhatMatKhau(string maTaiKhoan, string matKhauDaBam)
        {
            string sql = "UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE MaTaiKhoan = @MaTaiKhoan";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MatKhau", matKhauDaBam);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 11. Cập nhật vai trò (phân quyền)
        public bool capNhatVaiTro(string maTaiKhoan, string vaiTroMoi)
        {
            string sql = "UPDATE TaiKhoan SET VaiTro = @VaiTro WHERE MaTaiKhoan = @MaTaiKhoan";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@VaiTro", vaiTroMoi);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}

