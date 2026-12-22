using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCP.DTO;

namespace QLCP.DAL
{
    public class DALGiaoMon
    {
        // TODO: chép chuỗi kết nối đang chạy được trong DALHoaDon.cs vào đây
        private const string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True";

        // trangThai = null nghĩa là lấy tất cả
        public List<DTOMonGiao> LayDanhSach(string trangThai)
        {
            const string sql = @"
SELECT ct.MaChiTiet, ct.MaDonHang,
       CASE WHEN dh.HinhThucPhucVu = N'Mang đi' THEN N'Mang đi' ELSE b.TenBan END AS TenBan,
       sp.TenSanPham, ct.SoLuong, ct.YeuCauTuyChinh,
       ISNULL(ct.TrangThai, N'Chờ pha chế') AS TrangThai
FROM ChiTietDonHang ct
JOIN DonHang dh ON dh.MaDonHang = ct.MaDonHang
JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
LEFT JOIN Ban b ON b.MaBan = dh.MaBan
OUTER APPLY (SELECT MIN(ThoiDiemThanhToan) AS ThoiDiem
             FROM ThanhToan WHERE MaDonHang = dh.MaDonHang) tt
WHERE dh.TrangThai = N'Đã thanh toán'
  AND (@TrangThai IS NULL OR ct.TrangThai = @TrangThai)
ORDER BY tt.ThoiDiem, ct.MaDonHang, ct.MaChiTiet";

            var ds = new List<DTOMonGiao>();
            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 20).Value =
                    (object)trangThai ?? System.DBNull.Value;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new DTOMonGiao
                        {
                            MaChiTiet = r["MaChiTiet"].ToString(),
                            MaDonHang = r["MaDonHang"].ToString(),
                            TenBan = r["TenBan"].ToString(),
                            TenSanPham = r["TenSanPham"].ToString(),
                            SoLuong = (int)r["SoLuong"],
                            YeuCauTuyChinh = r["YeuCauTuyChinh"].ToString(),
                            TrangThai = r["TrangThai"].ToString()
                        });
                    }
                }
            }
            return ds;
        }

        // Chỉ món "Đã pha chế" của đơn đã thanh toán mới được giao
        public bool XacNhanDaGiao(string maChiTiet)
        {
            const string sql = @"
UPDATE ct SET TrangThai = N'Đã giao'
FROM ChiTietDonHang ct
JOIN DonHang dh ON dh.MaDonHang = ct.MaDonHang
WHERE ct.MaChiTiet = @MaChiTiet
  AND ct.TrangThai = N'Đã pha chế'
  AND dh.TrangThai = N'Đã thanh toán'";

            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaChiTiet", SqlDbType.VarChar, 15).Value = maChiTiet;
                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}