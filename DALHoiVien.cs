using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCP.DAL
{
    public class DALHoiVien : DBConnection
    {
        public List<DTOHoiVien> LayDanhSach(string tuKhoa)
        {
            var ds = new List<DTOHoiVien>();
            string sql = @"SELECT MaHoiVien, HoTen, SoDienThoai, ThongTinLienHe, DiemTichLuy
                           FROM HoiVien
                           WHERE DaXoa = 0
                             AND (@tk = '' OR MaHoiVien LIKE @like
                                  OR HoTen LIKE @like OR SoDienThoai LIKE @like)
                           ORDER BY MaHoiVien";
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tk", tuKhoa);
                    cmd.Parameters.AddWithValue("@like", "%" + tuKhoa + "%");
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            ds.Add(new DTOHoiVien
                            {
                                MaHoiVien = rd["MaHoiVien"].ToString(),
                                HoTen = rd["HoTen"].ToString(),
                                SoDienThoai = rd["SoDienThoai"].ToString(),
                                ThongTinLienHe = rd["ThongTinLienHe"] == DBNull.Value
                                    ? "" : rd["ThongTinLienHe"].ToString(),
                                DiemTichLuy = (int)rd["DiemTichLuy"]
                            });
                        }
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
            return ds;
        }

        public DTOHoiVien LayTheoMa(string ma)
        {
            return LayDanhSach(ma).Find(h => h.MaHoiVien == ma);
        }

        // SĐT đã tồn tại chưa (tính cả hội viên đã xóa mềm vì UNIQUE ở DB tính cả họ)
        public bool SDTDaTonTai(string sdt, string maLoaiTru)
        {
            string sql = "SELECT COUNT(*) FROM HoiVien WHERE SoDienThoai = @sdt AND MaHoiVien <> @ma";
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sdt", sdt);
                    cmd.Parameters.AddWithValue("@ma", maLoaiTru ?? "");
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public string SinhMaMoi()
        {
            string sql = @"SELECT ISNULL(MAX(CAST(SUBSTRING(MaHoiVien, 3, 10) AS INT)), 0) + 1
                           FROM HoiVien WHERE MaHoiVien LIKE 'HV%'";
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    int so = (int)cmd.ExecuteScalar();
                    return "HV" + so.ToString("000");
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool Them(DTOHoiVien hv)
        {
            string sql = @"INSERT INTO HoiVien (MaHoiVien, HoTen, SoDienThoai, ThongTinLienHe, DiemTichLuy, DaXoa)
                           VALUES (@ma, @ten, @sdt, @lh, 0, 0)";
            return ThucThi(sql, hv);
        }

        public bool Sua(DTOHoiVien hv)
        {
            string sql = @"UPDATE HoiVien
                           SET HoTen = @ten, SoDienThoai = @sdt, ThongTinLienHe = @lh
                           WHERE MaHoiVien = @ma AND DaXoa = 0";
            return ThucThi(sql, hv);
        }

        // Xóa mềm
        public bool Xoa(string ma)
        {
            string sql = "UPDATE HoiVien SET DaXoa = 1 WHERE MaHoiVien = @ma";
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // Hàm dùng chung cho Thêm và Sửa (cùng bộ tham số)
        private bool ThucThi(string sql, DTOHoiVien hv)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", hv.MaHoiVien);
                    cmd.Parameters.AddWithValue("@ten", hv.HoTen);
                    cmd.Parameters.AddWithValue("@sdt", hv.SoDienThoai);
                    cmd.Parameters.AddWithValue("@lh", (object)hv.ThongTinLienHe ?? DBNull.Value);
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
