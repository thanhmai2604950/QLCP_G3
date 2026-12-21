using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCP.DTO;

namespace QLCP.DAL
{
    public class DALHoaDon
    {
        // TODO: thay bằng chuỗi kết nối / lớp kết nối mà form thanh toán đang dùng
        private const string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True";

        public List<DTOHoaDonIn> TraCuu(string tuKhoa, DateTime? tuNgay, DateTime? denNgay)
        {
            const string sql = @"
SELECT hd.MaHoaDon, hd.ThoiDiemLap, hd.TongTien, hd.MaDonHang,
       dh.HinhThucPhucVu, b.TenBan, nv.HoTen AS TenNhanVien, hv.HoTen AS TenHoiVien,
       tt.PhuongThuc, tm.SoTienKhachDua, dt.TenDichVu, dt.MaThamChieu
FROM HoaDon hd
JOIN DonHang dh ON dh.MaDonHang = hd.MaDonHang
JOIN NhanVien nv ON nv.MaNhanVien = dh.MaNhanVien
LEFT JOIN Ban b ON b.MaBan = dh.MaBan
LEFT JOIN HoiVien hv ON hv.MaHoiVien = dh.MaHoiVien
OUTER APPLY (SELECT TOP 1 * FROM ThanhToan t
             WHERE t.MaDonHang = hd.MaDonHang
             ORDER BY t.ThoiDiemThanhToan DESC) tt
LEFT JOIN ThanhToanTienMat tm ON tm.MaGiaoDich = tt.MaGiaoDich
LEFT JOIN ThanhToanDienTu dt ON dt.MaGiaoDich = tt.MaGiaoDich
WHERE (@TuKhoa = N''
       OR hd.MaHoaDon LIKE N'%' + @TuKhoa + N'%'
       OR hd.MaDonHang LIKE N'%' + @TuKhoa + N'%'
       OR hv.HoTen LIKE N'%' + @TuKhoa + N'%'
       OR hv.SoDienThoai LIKE N'%' + @TuKhoa + N'%')
  AND (@TuNgay IS NULL OR hd.ThoiDiemLap >= @TuNgay)
  AND (@DenNgay IS NULL OR hd.ThoiDiemLap < DATEADD(DAY, 1, @DenNgay))
ORDER BY hd.ThoiDiemLap DESC";

            var ds = new List<DTOHoaDonIn>();
            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 100).Value = tuKhoa;
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value = (object)tuNgay ?? DBNull.Value;
                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value = (object)denNgay ?? DBNull.Value;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new DTOHoaDonIn
                        {
                            MaHoaDon = r["MaHoaDon"].ToString(),
                            ThoiDiemLap = (DateTime)r["ThoiDiemLap"],
                            TongTien = (decimal)r["TongTien"],
                            MaDonHang = r["MaDonHang"].ToString(),
                            HinhThucPhucVu = r["HinhThucPhucVu"].ToString(),
                            TenBan = r["TenBan"].ToString(),
                            TenNhanVien = r["TenNhanVien"].ToString(),
                            TenHoiVien = r["TenHoiVien"].ToString(),
                            PhuongThuc = r["PhuongThuc"].ToString(),
                            SoTienKhachDua = r["SoTienKhachDua"] as decimal?,
                            TenDichVu = r["TenDichVu"].ToString(),
                            MaThamChieu = r["MaThamChieu"].ToString()
                        });
                    }
                }
            }
            return ds;
        }

        public List<DTODongHoaDon> LayChiTiet(string maDonHang)
        {
            const string sql = @"
SELECT sp.TenSanPham, ct.SoLuong, ct.DonGia, ct.YeuCauTuyChinh
FROM ChiTietDonHang ct
JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
WHERE ct.MaDonHang = @MaDonHang
ORDER BY ct.MaChiTiet";

            var ds = new List<DTODongHoaDon>();
            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = maDonHang;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string ten = r["TenSanPham"].ToString();
                        string yeuCau = r["YeuCauTuyChinh"].ToString();
                        ds.Add(new DTODongHoaDon
                        {
                            TenMon = yeuCau.Length == 0 ? ten : ten + "\n(" + yeuCau + ")",
                            SoLuong = (int)r["SoLuong"],
                            DonGia = (decimal)r["DonGia"]
                        });
                    }
                }
            }
            return ds;
        }
    }
}