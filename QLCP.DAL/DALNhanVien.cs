using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; // Đổi thành Microsoft.Data.SqlClient nếu DBConnection.cs dùng loại đó

namespace QLCP.DAL
{
    public class DALNhanVien : DBConnection
    {
        // Hàm phụ đọc 1 dòng SqlDataReader sang DTONhanVien để tránh lặp code
        private DTONhanVien docMotNhanVien(SqlDataReader reader)
        {
            DTONhanVien nv = new DTONhanVien();
            nv.MaNhanVien = reader["MaNhanVien"].ToString();
            nv.HoTen = reader["HoTen"].ToString();
            nv.NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
            nv.GioiTinh = reader["GioiTinh"] == DBNull.Value ? "" : reader["GioiTinh"].ToString();
            nv.SoDienThoai = reader["SoDienThoai"].ToString();
            nv.DiaChi = reader["DiaChi"] == DBNull.Value ? "" : reader["DiaChi"].ToString();
            nv.ViTriCongViec = reader["ViTriCongViec"].ToString();
            return nv;
        }

        // 1. Lấy toàn bộ danh sách nhân viên
        public List<DTONhanVien> loadNhanVien()
        {
            List<DTONhanVien> ds = new List<DTONhanVien>();
            string sql = @"
                SELECT MaNhanVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, ViTriCongViec
                FROM NhanVien
                ORDER BY MaNhanVien ASC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ds.Add(docMotNhanVien(reader));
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

        // 2. Tìm kiếm theo tên, SĐT hoặc mã NV kết hợp lọc theo vị trí công việc
        public List<DTONhanVien> timVaLocNhanVien(string tuKhoa, string viTri)
        {
            List<DTONhanVien> ds = new List<DTONhanVien>();
            string sql = @"
                SELECT MaNhanVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, ViTriCongViec
                FROM NhanVien
                WHERE (@TuKhoa = N''
                       OR HoTen LIKE N'%' + @TuKhoa + N'%'
                       OR SoDienThoai LIKE '%' + @TuKhoa + '%'
                       OR MaNhanVien LIKE '%' + @TuKhoa + '%')
                  AND (@ViTri = N'' OR ViTriCongViec = @ViTri)
                ORDER BY MaNhanVien ASC";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                    cmd.Parameters.AddWithValue("@ViTri", viTri ?? "");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ds.Add(docMotNhanVien(reader));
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

        // 3. Lấy thông tin 1 nhân viên theo mã
        public DTONhanVien layNhanVienTheoMa(string maNhanVien)
        {
            DTONhanVien nv = null;
            string sql = @"
                SELECT MaNhanVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, ViTriCongViec
                FROM NhanVien
                WHERE MaNhanVien = @MaNhanVien";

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
                            nv = docMotNhanVien(reader);
                        }
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return nv;
        }

        // 4. Lấy mã nhân viên lớn nhất hiện có để tự sinh mã mới (VD: NV008 -> NV009)
        public string layMaNhanVienLonNhat()
        {
            string sql = @"
                SELECT TOP 1 MaNhanVien
                FROM NhanVien
                WHERE MaNhanVien LIKE 'NV%'
                ORDER BY LEN(MaNhanVien) DESC, MaNhanVien DESC";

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

        // 5. Kiểm tra mã nhân viên đã tồn tại chưa
        public bool tonTaiMaNhanVien(string maNhanVien)
        {
            string sql = "SELECT COUNT(1) FROM NhanVien WHERE MaNhanVien = @MaNhanVien";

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

        // 6. Kiểm tra số điện thoại đã tồn tại chưa (loại trừ chính nhân viên đang sửa nếu có)
        public bool tonTaiSoDienThoai(string soDienThoai, string maNhanVienBoQua = "")
        {
            string sql = @"
                SELECT COUNT(1)
                FROM NhanVien
                WHERE SoDienThoai = @SoDienThoai
                  AND (@MaBoQua = '' OR MaNhanVien <> @MaBoQua)";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
                    cmd.Parameters.AddWithValue("@MaBoQua", maNhanVienBoQua ?? "");
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 7. Kiểm tra nhân viên đã có tài khoản trong bảng TaiKhoan chưa
        public bool daCoTaiKhoan(string maNhanVien)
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

        // 8. Kiểm tra nhân viên đã phát sinh Đơn hàng, Phiếu nhập kho hoặc Phiếu xuất kho chưa
        public bool daPhatSinhChungTu(string maNhanVien)
        {
            string sql = @"
                SELECT
                    (SELECT COUNT(1) FROM DonHang WHERE MaNhanVien = @MaNhanVien) +
                    (SELECT COUNT(1) FROM PhieuNhapKho WHERE MaNhanVien = @MaNhanVien) +
                    (SELECT COUNT(1) FROM PhieuXuatKho WHERE MaNhanVien = @MaNhanVien)";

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

        // 9. Thêm nhân viên mới
        public bool themNhanVien(DTONhanVien nv)
        {
            string sql = @"
                INSERT INTO NhanVien (MaNhanVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, ViTriCongViec)
                VALUES (@MaNhanVien, @HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @DiaChi, @ViTriCongViec)";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                    cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh.Date);
                    cmd.Parameters.AddWithValue("@GioiTinh", string.IsNullOrWhiteSpace(nv.GioiTinh) ? (object)DBNull.Value : nv.GioiTinh);
                    cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(nv.DiaChi) ? (object)DBNull.Value : nv.DiaChi);
                    cmd.Parameters.AddWithValue("@ViTriCongViec", nv.ViTriCongViec);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 10. Cập nhật thông tin nhân viên
        public bool suaNhanVien(DTONhanVien nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    SoDienThoai = @SoDienThoai,
                    DiaChi = @DiaChi,
                    ViTriCongViec = @ViTriCongViec
                WHERE MaNhanVien = @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                    cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh.Date);
                    cmd.Parameters.AddWithValue("@GioiTinh", string.IsNullOrWhiteSpace(nv.GioiTinh) ? (object)DBNull.Value : nv.GioiTinh);
                    cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(nv.DiaChi) ? (object)DBNull.Value : nv.DiaChi);
                    cmd.Parameters.AddWithValue("@ViTriCongViec", nv.ViTriCongViec);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // 11. Xóa nhân viên theo mã
        public bool xoaNhanVien(string maNhanVien)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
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
