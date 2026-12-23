using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCP.DTO;

namespace QLCP.DAL
{
    public class DALPhaChe
    {
        // TODO: chép chuỗi kết nối đang chạy được trong DALHoaDon.cs vào đây
        private const string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True";

        public List<DTOMonPhaChe> LayDanhSachCho()
        {
            const string sql = @"
SELECT ct.MaChiTiet, ct.MaDonHang, sp.TenSanPham, ct.SoLuong, ct.YeuCauTuyChinh,
       ISNULL(ct.TrangThai, N'Chờ pha chế') AS TrangThai,
       ISNULL(b.TenBan, N'Mang đi') AS TenBan,
       dh.ThoiDiemTao
FROM ChiTietDonHang ct
JOIN DonHang dh ON dh.MaDonHang = ct.MaDonHang
JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
LEFT JOIN Ban b ON b.MaBan = dh.MaBan
WHERE dh.TrangThai = N'Đã thanh toán'
  AND ISNULL(ct.TrangThai, N'Chờ pha chế') IN (N'Chờ pha chế', N'Đang pha chế')
ORDER BY CAST(dh.ThoiDiemTao AS time), ct.MaDonHang, ct.MaChiTiet";

            var ds = new List<DTOMonPhaChe>();
            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new DTOMonPhaChe
                        {
                            MaChiTiet = r["MaChiTiet"].ToString(),
                            MaDonHang = r["MaDonHang"].ToString(),
                            TenBan = r["TenBan"].ToString(),
                            ThoiDiemTao = (DateTime)r["ThoiDiemTao"],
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

        // Chỉ cập nhật khi món vẫn đang ở trạng thái cũ, tránh 2 máy cập nhật chồng nhau
        public bool DoiTrangThai(string maChiTiet, string trangThaiCu, string trangThaiMoi)
        {
            const string sql = @"
UPDATE ct SET TrangThai = @Moi
FROM ChiTietDonHang ct
JOIN DonHang dh ON dh.MaDonHang = ct.MaDonHang
WHERE ct.MaChiTiet = @MaChiTiet
  AND dh.TrangThai = N'Đã thanh toán'
  AND ISNULL(ct.TrangThai, N'Chờ pha chế') = @Cu";

            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaChiTiet", SqlDbType.VarChar, 15).Value = maChiTiet;
                cmd.Parameters.Add("@Cu", SqlDbType.NVarChar, 20).Value = trangThaiCu;
                cmd.Parameters.Add("@Moi", SqlDbType.NVarChar, 20).Value = trangThaiMoi;
                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}