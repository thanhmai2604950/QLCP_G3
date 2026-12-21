using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCP.DTO;

namespace QLCP.DAL
{
    public class DALThanhToan : DBConnection
    {
        private const string PhuongThucTienMat = "Tiền mặt";
        private const string PhuongThucDienTu = "Điện tử";

        private SqlConnection TaoKetNoiMoi()
        {
            return new SqlConnection(conn.ConnectionString);
        }

        public List<DTODonHangChoThanhToan> LayDanhSachDonChoThanhToan(string tuKhoa)
        {
            List<DTODonHangChoThanhToan> danhSach = new List<DTODonHangChoThanhToan>();

            string sql = @"
                SELECT dh.MaDonHang,
                       dh.HinhThucPhucVu,
                       dh.TrangThai,
                       dh.ThoiDiemTao,
                       ISNULL(ct.TongTienTinhLai, dh.TongTien) AS TongTien,
                       ISNULL(ct.SoDongMon, 0) AS SoDongMon,
                       dh.MaBan,
                       b.TenBan,
                       dh.MaHoiVien,
                       hv.HoTen AS TenHoiVien,
                       hv.SoDienThoai AS SdtHoiVien,
                       ISNULL(hv.DiemTichLuy, 0) AS DiemHienTai,
                       dh.MaNhanVien,
                       nv.HoTen AS TenNhanVien
                FROM dbo.DonHang dh
                LEFT JOIN dbo.Ban b ON dh.MaBan = b.MaBan
                LEFT JOIN dbo.HoiVien hv ON dh.MaHoiVien = hv.MaHoiVien AND hv.DaXoa = 0
                INNER JOIN dbo.NhanVien nv ON dh.MaNhanVien = nv.MaNhanVien
                LEFT JOIN (
                    SELECT MaDonHang,
                           COUNT(*) AS SoDongMon,
                           SUM(CAST(SoLuong AS DECIMAL(12, 0)) * DonGia) AS TongTienTinhLai
                    FROM dbo.ChiTietDonHang
                    GROUP BY MaDonHang
                ) ct ON dh.MaDonHang = ct.MaDonHang
                WHERE dh.TrangThai = N'Chưa thanh toán'
                  AND (
                        @TuKhoa IS NULL
                        OR dh.MaDonHang LIKE N'%' + @TuKhoa + N'%'
                        OR ISNULL(b.TenBan, N'') LIKE N'%' + @TuKhoa + N'%'
                        OR ISNULL(hv.HoTen, N'') LIKE N'%' + @TuKhoa + N'%'
                        OR ISNULL(hv.SoDienThoai, N'') LIKE N'%' + @TuKhoa + N'%'
                      )
                ORDER BY dh.ThoiDiemTao ASC;";

            using (SqlConnection cn = TaoKetNoiMoi())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 100).Value = DBNull.Value;
                }
                else
                {
                    cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 100).Value = tuKhoa.Trim();
                }

                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(DocDonHangTuReader(reader));
                    }
                }
            }

            return danhSach;
        }

        public DTODonHangChoThanhToan LayDonHangTheoMa(string maDonHang)
        {
            string sql = @"
                SELECT dh.MaDonHang,
                       dh.HinhThucPhucVu,
                       dh.TrangThai,
                       dh.ThoiDiemTao,
                       ISNULL(ct.TongTienTinhLai, dh.TongTien) AS TongTien,
                       ISNULL(ct.SoDongMon, 0) AS SoDongMon,
                       dh.MaBan,
                       b.TenBan,
                       dh.MaHoiVien,
                       hv.HoTen AS TenHoiVien,
                       hv.SoDienThoai AS SdtHoiVien,
                       ISNULL(hv.DiemTichLuy, 0) AS DiemHienTai,
                       dh.MaNhanVien,
                       nv.HoTen AS TenNhanVien
                FROM dbo.DonHang dh
                LEFT JOIN dbo.Ban b ON dh.MaBan = b.MaBan
                LEFT JOIN dbo.HoiVien hv ON dh.MaHoiVien = hv.MaHoiVien AND hv.DaXoa = 0
                INNER JOIN dbo.NhanVien nv ON dh.MaNhanVien = nv.MaNhanVien
                LEFT JOIN (
                    SELECT MaDonHang,
                           COUNT(*) AS SoDongMon,
                           SUM(CAST(SoLuong AS DECIMAL(12, 0)) * DonGia) AS TongTienTinhLai
                    FROM dbo.ChiTietDonHang
                    GROUP BY MaDonHang
                ) ct ON dh.MaDonHang = ct.MaDonHang
                WHERE dh.MaDonHang = @MaDonHang;";

            using (SqlConnection cn = TaoKetNoiMoi())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = maDonHang;
                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return DocDonHangTuReader(reader);
                    }
                }
            }

            return null;
        }

        public List<DTOChiTietDonHang> LayChiTietDonHang(string maDonHang)
        {
            using (SqlConnection cn = TaoKetNoiMoi())
            {
                cn.Open();
                return LayChiTietDonHangInternal(cn, null, maDonHang);
            }
        }

        public DTOKetQuaThanhToan ThucHienThanhToan(DTOYeuCauThanhToan request, decimal tyLeQuyDoiDiem)
        {
            DTOKetQuaThanhToan ketQua = new DTOKetQuaThanhToan();
            DateTime thoiDiem = DateTime.Now;

            using (SqlConnection cn = TaoKetNoiMoi())
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        // 1. Khóa và kiểm tra trạng thái đơn hàng
                        string sqlCheckDh = @"
                            SELECT dh.MaDonHang,
                                   dh.HinhThucPhucVu,
                                   dh.TrangThai,
                                   dh.ThoiDiemTao,
                                   dh.TongTien,
                                   dh.MaBan,
                                   b.TenBan,
                                   dh.MaHoiVien,
                                   hv.HoTen AS TenHoiVien,
                                   hv.SoDienThoai AS SdtHoiVien,
                                   ISNULL(hv.DiemTichLuy, 0) AS DiemHienTai,
                                   dh.MaNhanVien,
                                   nv.HoTen AS TenNhanVien
                            FROM dbo.DonHang dh WITH (UPDLOCK, HOLDLOCK)
                            LEFT JOIN dbo.Ban b ON dh.MaBan = b.MaBan
                            LEFT JOIN dbo.HoiVien hv ON dh.MaHoiVien = hv.MaHoiVien AND hv.DaXoa = 0
                            INNER JOIN dbo.NhanVien nv ON dh.MaNhanVien = nv.MaNhanVien
                            WHERE dh.MaDonHang = @MaDonHang;";

                        DTODonHangChoThanhToan donHang = null;
                        using (SqlCommand cmd = new SqlCommand(sqlCheckDh, cn, tran))
                        {
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    donHang = new DTODonHangChoThanhToan
                                    {
                                        MaDonHang = reader["MaDonHang"].ToString(),
                                        HinhThucPhucVu = reader["HinhThucPhucVu"] == DBNull.Value ? null : reader["HinhThucPhucVu"].ToString(),
                                        TrangThai = reader["TrangThai"].ToString(),
                                        ThoiDiemTao = Convert.ToDateTime(reader["ThoiDiemTao"]),
                                        TongTien = Convert.ToDecimal(reader["TongTien"]),
                                        MaBan = reader["MaBan"] == DBNull.Value ? null : reader["MaBan"].ToString(),
                                        TenBan = reader["TenBan"] == DBNull.Value ? null : reader["TenBan"].ToString(),
                                        MaHoiVien = reader["MaHoiVien"] == DBNull.Value ? null : reader["MaHoiVien"].ToString(),
                                        TenHoiVien = reader["TenHoiVien"] == DBNull.Value ? null : reader["TenHoiVien"].ToString(),
                                        SdtHoiVien = reader["SdtHoiVien"] == DBNull.Value ? null : reader["SdtHoiVien"].ToString(),
                                        DiemHienTai = Convert.ToInt32(reader["DiemHienTai"]),
                                        MaNhanVien = reader["MaNhanVien"].ToString(),
                                        TenNhanVien = reader["TenNhanVien"].ToString()
                                    };
                                }
                            }
                        }

                        if (donHang == null)
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Không tìm thấy đơn hàng.";
                            return ketQua;
                        }

                        if (!string.Equals(donHang.TrangThai, "Chưa thanh toán", StringComparison.Ordinal))
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Đơn hàng hiện ở trạng thái '" + donHang.TrangThai + "', không thể thanh toán.";
                            return ketQua;
                        }

                        // 2. Kiểm tra đơn hàng chưa có hóa đơn (ràng buộc UQ_HoaDon_MaDonHang)
                        string sqlCheckHd = "SELECT COUNT(1) FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaDonHang = @MaDonHang;";
                        using (SqlCommand cmd = new SqlCommand(sqlCheckHd, cn, tran))
                        {
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            {
                                tran.Rollback();
                                ketQua.ThanhCong = false;
                                ketQua.ThongBao = "Đơn hàng này đã được lập hóa đơn trước đó.";
                                return ketQua;
                            }
                        }

                        // 3. Đọc chi tiết đơn hàng và tính lại tổng tiền chính xác từ DB
                        List<DTOChiTietDonHang> chiTiet = LayChiTietDonHangInternal(cn, tran, request.MaDonHang);
                        if (chiTiet.Count == 0)
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Đơn hàng chưa có món nào, không thể thanh toán.";
                            return ketQua;
                        }

                        decimal tongTien = 0m;
                        foreach (DTOChiTietDonHang item in chiTiet)
                        {
                            tongTien += (decimal)item.SoLuong * item.DonGia;
                        }

                        if (tongTien <= 0m)
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Tổng tiền đơn hàng phải lớn hơn 0.";
                            return ketQua;
                        }

                        // 4. Kiểm tra lại số tiền khách đưa với phương thức Tiền mặt (ràng buộc liên bảng)
                        if (string.Equals(request.PhuongThuc, PhuongThucTienMat, StringComparison.Ordinal)
                            && request.SoTienKhachDua < tongTien)
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Số tiền không hợp lệ";
                            return ketQua;
                        }

                        // 5. Sinh mã giao dịch (GDyyyyMMddNNN) và mã hóa đơn (HDyyyyMMddNNN)
                        string prefixGd = "GD" + thoiDiem.ToString("yyyyMMdd");
                        string prefixHd = "HD" + thoiDiem.ToString("yyyyMMdd");
                        string maGiaoDich = TaoMaMoi(cn, tran, "ThanhToan", "MaGiaoDich", prefixGd, 3);
                        string maHoaDon = TaoMaMoi(cn, tran, "HoaDon", "MaHoaDon", prefixHd, 3);

                        // 6. Ghi bảng cha ThanhToan
                        string sqlInsertTt = @"
                            INSERT INTO dbo.ThanhToan (MaGiaoDich, MaDonHang, SoTien, PhuongThuc, ThoiDiemThanhToan)
                            VALUES (@MaGiaoDich, @MaDonHang, @SoTien, @PhuongThuc, @ThoiDiemThanhToan);";

                        using (SqlCommand cmd = new SqlCommand(sqlInsertTt, cn, tran))
                        {
                            cmd.Parameters.Add("@MaGiaoDich", SqlDbType.VarChar, 20).Value = maGiaoDich;
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            cmd.Parameters.Add("@SoTien", SqlDbType.Decimal).Value = tongTien;
                            cmd.Parameters["@SoTien"].Precision = 12;
                            cmd.Parameters["@SoTien"].Scale = 0;
                            cmd.Parameters.Add("@PhuongThuc", SqlDbType.NVarChar, 10).Value = request.PhuongThuc;
                            cmd.Parameters.Add("@ThoiDiemThanhToan", SqlDbType.DateTime).Value = thoiDiem;
                            cmd.ExecuteNonQuery();
                        }

                        // 7. Ghi đúng 1 bảng con (ThanhToanTienMat HOẶC ThanhToanDienTu)
                        DTOThanhToan thanhToanDto;
                        if (string.Equals(request.PhuongThuc, PhuongThucTienMat, StringComparison.Ordinal))
                        {
                            string sqlInsertTm = @"
                                INSERT INTO dbo.ThanhToanTienMat (MaGiaoDich, SoTienKhachDua)
                                VALUES (@MaGiaoDich, @SoTienKhachDua);";

                            using (SqlCommand cmd = new SqlCommand(sqlInsertTm, cn, tran))
                            {
                                cmd.Parameters.Add("@MaGiaoDich", SqlDbType.VarChar, 20).Value = maGiaoDich;
                                cmd.Parameters.Add("@SoTienKhachDua", SqlDbType.Decimal).Value = request.SoTienKhachDua;
                                cmd.Parameters["@SoTienKhachDua"].Precision = 12;
                                cmd.Parameters["@SoTienKhachDua"].Scale = 0;
                                cmd.ExecuteNonQuery();
                            }

                            thanhToanDto = new DTOThanhToanTienMat
                            {
                                MaGiaoDich = maGiaoDich,
                                MaDonHang = request.MaDonHang,
                                SoTien = tongTien,
                                PhuongThuc = request.PhuongThuc,
                                ThoiDiemThanhToan = thoiDiem,
                                SoTienKhachDua = request.SoTienKhachDua
                            };

                            ketQua.TienKhachDua = request.SoTienKhachDua;
                            ketQua.TienTraLai = request.SoTienKhachDua - tongTien;
                        }
                        else if (string.Equals(request.PhuongThuc, PhuongThucDienTu, StringComparison.Ordinal))
                        {
                            string maThamChieu = string.IsNullOrWhiteSpace(request.MaThamChieu)
                                ? null
                                : request.MaThamChieu.Trim();

                            string sqlInsertDt = @"
                                INSERT INTO dbo.ThanhToanDienTu (MaGiaoDich, MaThamChieu, TenDichVu)
                                VALUES (@MaGiaoDich, @MaThamChieu, @TenDichVu);";

                            using (SqlCommand cmd = new SqlCommand(sqlInsertDt, cn, tran))
                            {
                                cmd.Parameters.Add("@MaGiaoDich", SqlDbType.VarChar, 20).Value = maGiaoDich;
                                cmd.Parameters.Add("@MaThamChieu", SqlDbType.VarChar, 50).Value =
                                    maThamChieu == null ? (object)DBNull.Value : maThamChieu;
                                cmd.Parameters.Add("@TenDichVu", SqlDbType.NVarChar, 50).Value = request.TenDichVu.Trim();
                                cmd.ExecuteNonQuery();
                            }

                            thanhToanDto = new DTOThanhToanDienTu
                            {
                                MaGiaoDich = maGiaoDich,
                                MaDonHang = request.MaDonHang,
                                SoTien = tongTien,
                                PhuongThuc = request.PhuongThuc,
                                ThoiDiemThanhToan = thoiDiem,
                                MaThamChieu = maThamChieu,
                                TenDichVu = request.TenDichVu.Trim()
                            };

                            ketQua.TenDichVu = request.TenDichVu.Trim();
                            ketQua.MaThamChieu = maThamChieu;
                        }
                        else
                        {
                            tran.Rollback();
                            ketQua.ThanhCong = false;
                            ketQua.ThongBao = "Phương thức thanh toán không hợp lệ.";
                            return ketQua;
                        }

                        // 8. Cập nhật trạng thái đơn hàng -> 'Đã thanh toán' và chốt tổng tiền
                        string sqlUpdateDh = @"
                            UPDATE dbo.DonHang
                            SET TrangThai = N'Đã thanh toán',
                                TongTien = @TongTien
                            WHERE MaDonHang = @MaDonHang;";

                        using (SqlCommand cmd = new SqlCommand(sqlUpdateDh, cn, tran))
                        {
                            cmd.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                            cmd.Parameters["@TongTien"].Precision = 12;
                            cmd.Parameters["@TongTien"].Scale = 0;
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            cmd.ExecuteNonQuery();
                        }

                        // 9. Đảm bảo các dòng món chưa có trạng thái sẽ chuyển sang 'Chờ pha chế'
                        string sqlUpdateCt = @"
                            UPDATE dbo.ChiTietDonHang
                            SET TrangThai = N'Chờ pha chế'
                            WHERE MaDonHang = @MaDonHang AND TrangThai IS NULL;";

                        using (SqlCommand cmd = new SqlCommand(sqlUpdateCt, cn, tran))
                        {
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            cmd.ExecuteNonQuery();
                        }

                        // 10. Lập hóa đơn (HoaDon)
                        string sqlInsertHd = @"
                            INSERT INTO dbo.HoaDon (MaHoaDon, ThoiDiemLap, TongTien, MaDonHang)
                            VALUES (@MaHoaDon, @ThoiDiemLap, @TongTien, @MaDonHang);";

                        using (SqlCommand cmd = new SqlCommand(sqlInsertHd, cn, tran))
                        {
                            cmd.Parameters.Add("@MaHoaDon", SqlDbType.VarChar, 15).Value = maHoaDon;
                            cmd.Parameters.Add("@ThoiDiemLap", SqlDbType.DateTime).Value = thoiDiem;
                            cmd.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                            cmd.Parameters["@TongTien"].Precision = 12;
                            cmd.Parameters["@TongTien"].Scale = 0;
                            cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = request.MaDonHang;
                            cmd.ExecuteNonQuery();
                        }

                        // 11. Cộng điểm tích lũy cho hội viên (nếu đơn có gắn hội viên còn hoạt động)
                        int diemCong = 0;
                        int diemSauKhiCong = donHang.DiemHienTai;

                        if (!string.IsNullOrEmpty(donHang.MaHoiVien) && tyLeQuyDoiDiem > 0m)
                        {
                            bool hoiVienHopLe = false;
                            int diemHienTaiDb = 0;

                            string sqlCheckHv = @"
                                SELECT DiemTichLuy, DaXoa
                                FROM dbo.HoiVien WITH (UPDLOCK, HOLDLOCK)
                                WHERE MaHoiVien = @MaHoiVien;";

                            using (SqlCommand cmd = new SqlCommand(sqlCheckHv, cn, tran))
                            {
                                cmd.Parameters.Add("@MaHoiVien", SqlDbType.VarChar, 10).Value = donHang.MaHoiVien;
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        bool daXoa = Convert.ToBoolean(reader["DaXoa"]);
                                        if (!daXoa)
                                        {
                                            hoiVienHopLe = true;
                                            diemHienTaiDb = Convert.ToInt32(reader["DiemTichLuy"]);
                                        }
                                    }
                                }
                            }

                            if (hoiVienHopLe)
                            {
                                diemCong = (int)Math.Floor(tongTien / tyLeQuyDoiDiem);
                                diemSauKhiCong = diemHienTaiDb + diemCong;

                                if (diemCong > 0)
                                {
                                    string sqlUpdateHv = @"
                                        UPDATE dbo.HoiVien
                                        SET DiemTichLuy = DiemTichLuy + @DiemCong
                                        WHERE MaHoiVien = @MaHoiVien;";

                                    using (SqlCommand cmd = new SqlCommand(sqlUpdateHv, cn, tran))
                                    {
                                        cmd.Parameters.Add("@DiemCong", SqlDbType.Int).Value = diemCong;
                                        cmd.Parameters.Add("@MaHoiVien", SqlDbType.VarChar, 10).Value = donHang.MaHoiVien;
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        tran.Commit();

                        donHang.TrangThai = "Đã thanh toán";
                        donHang.TongTien = tongTien;
                        donHang.SoDongMon = chiTiet.Count;

                        ketQua.ThanhCong = true;
                        ketQua.ThongBao = "Thanh toán đơn hàng thành công.";
                        ketQua.DonHang = donHang;
                        ketQua.ChiTietDonHang = chiTiet;
                        ketQua.ThanhToan = thanhToanDto;
                        ketQua.HoaDon = new DTOHoaDon
                        {
                            MaHoaDon = maHoaDon,
                            ThoiDiemLap = thoiDiem,
                            TongTien = tongTien,
                            MaDonHang = request.MaDonHang
                        };
                        ketQua.DiemCong = diemCong;
                        ketQua.DiemSauKhiCong = diemSauKhiCong;

                        return ketQua;
                    }
                    catch
                    {
                        try
                        {
                            tran.Rollback();
                        }
                        catch
                        {
                            // Bỏ qua lỗi rollback nếu kết nối đã mất
                        }
                        throw;
                    }
                }
            }
        }

        private List<DTOChiTietDonHang> LayChiTietDonHangInternal(SqlConnection cn, SqlTransaction tran, string maDonHang)
        {
            List<DTOChiTietDonHang> list = new List<DTOChiTietDonHang>();

            string sql = @"
                SELECT ct.MaChiTiet,
                       ct.MaDonHang,
                       ct.MaSanPham,
                       sp.TenSanPham,
                       ct.SoLuong,
                       ct.DonGia,
                       ct.YeuCauTuyChinh,
                       ct.TrangThai
                FROM dbo.ChiTietDonHang ct
                INNER JOIN dbo.SanPham sp ON ct.MaSanPham = sp.MaSanPham
                WHERE ct.MaDonHang = @MaDonHang
                ORDER BY ct.MaChiTiet ASC;";

            using (SqlCommand cmd = tran == null ? new SqlCommand(sql, cn) : new SqlCommand(sql, cn, tran))
            {
                cmd.Parameters.Add("@MaDonHang", SqlDbType.VarChar, 15).Value = maDonHang;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    int stt = 1;
                    while (reader.Read())
                    {
                        list.Add(new DTOChiTietDonHang
                        {
                            MaCTDH = reader["MaChiTiet"].ToString(),
                            STT = stt++,
                            MaDonHang = reader["MaDonHang"].ToString(),
                            MaSanPham = reader["MaSanPham"].ToString(),
                            TenSanPham = reader["TenSanPham"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            DonGia = Convert.ToInt32(reader["DonGia"]),
                            YeuCau = reader["YeuCauTuyChinh"] == DBNull.Value ? "" : reader["YeuCauTuyChinh"].ToString(),
                            TrangThai = reader["TrangThai"] == DBNull.Value ? "Chờ pha chế" : reader["TrangThai"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        private DTODonHangChoThanhToan DocDonHangTuReader(SqlDataReader reader)
        {
            return new DTODonHangChoThanhToan
            {
                MaDonHang = reader["MaDonHang"].ToString(),
                HinhThucPhucVu = reader["HinhThucPhucVu"] == DBNull.Value ? null : reader["HinhThucPhucVu"].ToString(),
                TrangThai = reader["TrangThai"].ToString(),
                ThoiDiemTao = Convert.ToDateTime(reader["ThoiDiemTao"]),
                TongTien = Convert.ToDecimal(reader["TongTien"]),
                SoDongMon = Convert.ToInt32(reader["SoDongMon"]),
                MaBan = reader["MaBan"] == DBNull.Value ? null : reader["MaBan"].ToString(),
                TenBan = reader["TenBan"] == DBNull.Value ? null : reader["TenBan"].ToString(),
                MaHoiVien = reader["MaHoiVien"] == DBNull.Value ? null : reader["MaHoiVien"].ToString(),
                TenHoiVien = reader["TenHoiVien"] == DBNull.Value ? null : reader["TenHoiVien"].ToString(),
                SdtHoiVien = reader["SdtHoiVien"] == DBNull.Value ? null : reader["SdtHoiVien"].ToString(),
                DiemHienTai = Convert.ToInt32(reader["DiemHienTai"]),
                MaNhanVien = reader["MaNhanVien"].ToString(),
                TenNhanVien = reader["TenNhanVien"].ToString()
            };
        }

        private string TaoMaMoi(SqlConnection cn, SqlTransaction tran, string tenBang, string tenCotMa, string prefix, int doDaiSo)
        {
            string sql = "SELECT TOP 1 " + tenCotMa +
                         " FROM dbo." + tenBang + " WITH (UPDLOCK, HOLDLOCK)" +
                         " WHERE " + tenCotMa + " LIKE @Prefix + '%'" +
                         " ORDER BY LEN(" + tenCotMa + ") DESC, " + tenCotMa + " DESC;";

            using (SqlCommand cmd = new SqlCommand(sql, cn, tran))
            {
                cmd.Parameters.Add("@Prefix", SqlDbType.VarChar, 20).Value = prefix;
                object result = cmd.ExecuteScalar();
                int soThuTu = 1;

                if (result != null && result != DBNull.Value)
                {
                    string maCu = result.ToString();
                    if (maCu.Length > prefix.Length)
                    {
                        int soCu;
                        if (int.TryParse(maCu.Substring(prefix.Length), out soCu))
                        {
                            soThuTu = soCu + 1;
                        }
                    }
                }

                return prefix + soThuTu.ToString().PadLeft(doDaiSo, '0');
            }
        }
    }
}
