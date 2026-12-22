using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCP.DTO;

namespace QLCP.DAL
{
    public class DALBaoCao
    {
        // TODO: chép chuỗi kết nối đang chạy được ở các DAL khác vào đây
        private const string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True";

        // Báo cáo khung giờ: "ThoiDiem" = thời điểm thanh toán thành công (đúng đặc tả UC10.3).
        // Muốn tính theo thời điểm tạo đơn thì đổi thành "ThoiDiemTao".
        private const string CotGio = "ThoiDiem";

        // Mỗi đơn đã thanh toán = 1 dòng (không bị nhân đôi khi nối chi tiết/thanh toán)
        private const string CteDon = @"
WITH DonTT AS (
    SELECT dh.MaDonHang, dh.MaHoiVien, dh.ThoiDiemTao,
           MIN(tt.ThoiDiemThanhToan) AS ThoiDiem, SUM(tt.SoTien) AS SoTien
    FROM DonHang dh
    JOIN ThanhToan tt ON tt.MaDonHang = dh.MaDonHang
    WHERE dh.TrangThai = N'Đã thanh toán'
    GROUP BY dh.MaDonHang, dh.MaHoiVien, dh.ThoiDiemTao)
";
        private const string LocNgay = " d.ThoiDiem >= @Tu AND d.ThoiDiem < DATEADD(DAY, 1, @Den) ";

        // ---------- Hàm dùng chung ----------
        private static List<T> Doc<T>(string sql, Action<SqlParameterCollection> thamSo,
                                      Func<SqlDataReader, T> map)
        {
            var ds = new List<T>();
            using (var conn = new SqlConnection(ChuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (thamSo != null) thamSo(cmd.Parameters);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ds.Add(map(r));
            }
            return ds;
        }

        private static void ThamSoNgay(SqlParameterCollection p, DateTime tu, DateTime den)
        {
            p.Add("@Tu", SqlDbType.DateTime).Value = tu.Date;
            p.Add("@Den", SqlDbType.DateTime).Value = den.Date;
        }

        private static object GiaTri(string s)
        {
            return string.IsNullOrEmpty(s) ? (object)DBNull.Value : s;
        }

        // ---------- 5 báo cáo ----------
        public List<DTOBaoCaoDoanhThu> DoanhThu(DateTime tu, DateTime den)
        {
            string sql = CteDon + @"
SELECT CAST(d.ThoiDiem AS date) AS Ngay, COUNT(*) AS SoDon, SUM(d.SoTien) AS DoanhThu
FROM DonTT d
WHERE" + LocNgay + @"
GROUP BY CAST(d.ThoiDiem AS date)
ORDER BY Ngay";
            return Doc(sql, p => ThamSoNgay(p, tu, den), r => new DTOBaoCaoDoanhThu
            {
                Ngay = (DateTime)r["Ngay"],
                SoDon = (int)r["SoDon"],
                DoanhThu = (decimal)r["DoanhThu"]
            });
        }

        public List<DTOBaoCaoSanPham> SanPhamBanChay(DateTime tu, DateTime den, string maLoai)
        {
            string sql = CteDon + @"
SELECT sp.MaSanPham, sp.TenSanPham, l.TenLoai,
       SUM(ct.SoLuong) AS SoLuongBan, SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
FROM DonTT d
JOIN ChiTietDonHang ct ON ct.MaDonHang = d.MaDonHang
JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
JOIN LoaiSanPham l ON l.MaLoai = sp.MaLoai
WHERE" + LocNgay + @" AND (@MaLoai IS NULL OR sp.MaLoai = @MaLoai)
GROUP BY sp.MaSanPham, sp.TenSanPham, l.TenLoai
ORDER BY SUM(ct.SoLuong) DESC, sp.MaSanPham";
            return Doc(sql, p =>
            {
                ThamSoNgay(p, tu, den);
                p.Add("@MaLoai", SqlDbType.VarChar, 10).Value = GiaTri(maLoai);
            }, r => new DTOBaoCaoSanPham
            {
                MaSanPham = r["MaSanPham"].ToString(),
                TenSanPham = r["TenSanPham"].ToString(),
                TenLoai = r["TenLoai"].ToString(),
                SoLuongBan = (int)r["SoLuongBan"],
                DoanhThu = (decimal)r["DoanhThu"]
            });
        }

        public List<DTOBaoCaoKhungGio> DonTheoKhungGio(DateTime tu, DateTime den)
        {
            string c = "d." + CotGio;
            string sql = CteDon + @"
SELECT h.Gio, ISNULL(x.SoDon, 0) AS SoDon
FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),
             (12),(13),(14),(15),(16),(17),(18),(19),(20),(21),(22),(23)) h(Gio)
LEFT JOIN (SELECT DATEPART(HOUR, " + c + @") AS Gio, COUNT(*) AS SoDon
           FROM DonTT d
           WHERE " + c + " >= @Tu AND " + c + @" < DATEADD(DAY, 1, @Den)
           GROUP BY DATEPART(HOUR, " + c + @")) x ON x.Gio = h.Gio
ORDER BY h.Gio";
            return Doc(sql, p => ThamSoNgay(p, tu, den), r => new DTOBaoCaoKhungGio
            {
                Gio = (int)r["Gio"],
                SoDon = (int)r["SoDon"]
            });
        }

        public List<DTOBaoCaoTonKho> TonKho(string maNguyenVatLieu)
        {
            const string sql = @"
SELECT MaNguyenVatLieu, TenNguyenVatLieu, DonViTinh, SoLuongTon
FROM NguyenVatLieu
WHERE @Ma IS NULL OR MaNguyenVatLieu = @Ma
ORDER BY MaNguyenVatLieu";
            return Doc(sql, p => p.Add("@Ma", SqlDbType.VarChar, 10).Value = GiaTri(maNguyenVatLieu),
                r => new DTOBaoCaoTonKho
                {
                    MaNguyenVatLieu = r["MaNguyenVatLieu"].ToString(),
                    TenNguyenVatLieu = r["TenNguyenVatLieu"].ToString(),
                    DonViTinh = r["DonViTinh"].ToString(),
                    SoLuongTon = (decimal)r["SoLuongTon"]
                });
        }

        public List<DTOBaoCaoHoiVien> LuotMuaHoiVien(DateTime tu, DateTime den, string maHoiVien)
        {
            string sql = CteDon + @"
SELECT hv.MaHoiVien, hv.HoTen, hv.SoDienThoai,
       COUNT(*) AS SoLuotMua, SUM(d.SoTien) AS TongChiTieu
FROM DonTT d
JOIN HoiVien hv ON hv.MaHoiVien = d.MaHoiVien
WHERE" + LocNgay + @" AND (@Ma IS NULL OR hv.MaHoiVien = @Ma)
GROUP BY hv.MaHoiVien, hv.HoTen, hv.SoDienThoai
ORDER BY COUNT(*) DESC, SUM(d.SoTien) DESC, hv.MaHoiVien";
            return Doc(sql, p =>
            {
                ThamSoNgay(p, tu, den);
                p.Add("@Ma", SqlDbType.VarChar, 10).Value = GiaTri(maHoiVien);
            }, r => new DTOBaoCaoHoiVien
            {
                MaHoiVien = r["MaHoiVien"].ToString(),
                HoTen = r["HoTen"].ToString(),
                SoDienThoai = r["SoDienThoai"].ToString(),
                SoLuotMua = (int)r["SoLuotMua"],
                TongChiTieu = (decimal)r["TongChiTieu"]
            });
        }

        // ---------- Danh sách cho ComboBox bộ lọc ----------
        public List<DTOLuaChonBaoCao> DanhSachLoaiSanPham()
        {
            return Doc("SELECT MaLoai, TenLoai FROM LoaiSanPham ORDER BY TenLoai", null,
                r => new DTOLuaChonBaoCao { Ma = r["MaLoai"].ToString(), Ten = r["TenLoai"].ToString() });
        }

        public List<DTOLuaChonBaoCao> DanhSachNguyenVatLieu()
        {
            return Doc("SELECT MaNguyenVatLieu, TenNguyenVatLieu FROM NguyenVatLieu ORDER BY TenNguyenVatLieu", null,
                r => new DTOLuaChonBaoCao { Ma = r["MaNguyenVatLieu"].ToString(), Ten = r["TenNguyenVatLieu"].ToString() });
        }

        public List<DTOLuaChonBaoCao> DanhSachHoiVien()
        {
            return Doc(@"SELECT MaHoiVien,
                                HoTen + N' - ' + SoDienThoai + CASE WHEN DaXoa = 1 THEN N' (đã xóa)' ELSE N'' END AS Ten
                         FROM HoiVien ORDER BY HoTen", null,
                r => new DTOLuaChonBaoCao { Ma = r["MaHoiVien"].ToString(), Ten = r["Ten"].ToString() });
        }
    }
}