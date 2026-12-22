using QLCP.DTO;
using System;
using System.Data;
using System.Data.SqlClient; // Đổi thành Microsoft.Data.SqlClient nếu DBConnection.cs dùng gói đó

namespace QLCP.DAL
{
    public class DALThongTinCaNhan : DBConnection
    {
        // 1. Lấy thông tin cá nhân (NhanVien) kết hợp thông tin tài khoản (TaiKhoan) theo MaNhanVien
        public DTOThongTinCaNhan layThongTinCaNhan(string maNhanVien)
        {
            DTOThongTinCaNhan tt = null;

            string sql = @"
                SELECT nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.GioiTinh,
                       nv.SoDienThoai, nv.DiaChi, nv.ViTriCongViec,
                       tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai
                FROM NhanVien nv
                LEFT JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
                WHERE nv.MaNhanVien = @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tt = new DTOThongTinCaNhan();
                            tt.MaNhanVien = reader["MaNhanVien"].ToString();
                            tt.HoTen = reader["HoTen"].ToString();
                            tt.NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                            tt.GioiTinh = reader["GioiTinh"] == DBNull.Value ? "" : reader["GioiTinh"].ToString();
                            tt.SoDienThoai = reader["SoDienThoai"].ToString();
                            tt.DiaChi = reader["DiaChi"] == DBNull.Value ? "" : reader["DiaChi"].ToString();
                            tt.ViTriCongViec = reader["ViTriCongViec"].ToString();

                            tt.MaTaiKhoan = reader["MaTaiKhoan"] == DBNull.Value ? "" : reader["MaTaiKhoan"].ToString();
                            tt.TenDangNhap = reader["TenDangNhap"] == DBNull.Value ? "" : reader["TenDangNhap"].ToString();
                            tt.VaiTro = reader["VaiTro"] == DBNull.Value ? "" : reader["VaiTro"].ToString();
                            tt.TrangThai = reader["TrangThai"] == DBNull.Value ? "" : reader["TrangThai"].ToString();
                        }
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return tt;
        }

        // 2. Kiểm tra số điện thoại đã thuộc về nhân viên khác chưa (bỏ qua chính MaNhanVien đang sửa)
        public bool tonTaiSoDienThoai(string soDienThoai, string maNhanVienBoQua)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM NhanVien
                WHERE SoDienThoai = @SoDienThoai
                  AND MaNhanVien <> @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVienBoQua);

                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());
                    return soLuong > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 3. Cập nhật 5 trường thông tin cá nhân được phép sửa vào bảng NhanVien
        public bool capNhatThongTinCaNhan(DTOThongTinCaNhan tt)
        {
            string sql = @"
                UPDATE NhanVien
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    SoDienThoai = @SoDienThoai,
                    DiaChi = @DiaChi
                WHERE MaNhanVien = @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", tt.MaNhanVien);
                    cmd.Parameters.AddWithValue("@HoTen", tt.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", tt.NgaySinh.Date);

                    // Cột GioiTinh có CHECK (Nam / Nữ / Khác) và cho phép NULL -> rỗng phải truyền DBNull.Value
                    cmd.Parameters.AddWithValue("@GioiTinh",
                        string.IsNullOrEmpty(tt.GioiTinh) ? (object)DBNull.Value : tt.GioiTinh);

                    cmd.Parameters.AddWithValue("@SoDienThoai", tt.SoDienThoai);

                    cmd.Parameters.AddWithValue("@DiaChi",
                        string.IsNullOrEmpty(tt.DiaChi) ? (object)DBNull.Value : tt.DiaChi);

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
