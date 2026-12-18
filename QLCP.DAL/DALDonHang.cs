using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALDonHang : DBConnection
    {
        public DTODonHang LayDonHangTheoMa(string maDonHang)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = @"SELECT dh.MaDonHang, dh.ThoiDiemTao, dh.HinhThucPhucVu, dh.MaBan,
                                      b.TenBan, dh.MaNhanVien, dh.MaHoiVien, hv.HoTen AS TenHoiVien,
                                      dh.TrangThai, dh.TongTien
                               FROM DonHang dh
                               LEFT JOIN Ban b ON dh.MaBan = b.MaBan
                               LEFT JOIN HoiVien hv ON dh.MaHoiVien = hv.MaHoiVien
                               WHERE dh.MaDonHang = @MaDonHang";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        return new DTODonHang
                        {
                            MaDonHang = reader["MaDonHang"].ToString(),
                            NgayTao = Convert.ToDateTime(reader["ThoiDiemTao"]),
                            HinhThuc = reader["HinhThucPhucVu"] == DBNull.Value ? "" : reader["HinhThucPhucVu"].ToString(),
                            MaBan = reader["MaBan"] == DBNull.Value ? null : reader["MaBan"].ToString(),
                            TenBan = reader["TenBan"] == DBNull.Value ? "" : reader["TenBan"].ToString(),
                            MaNhanVien = reader["MaNhanVien"].ToString(),
                            MaHoiVien = reader["MaHoiVien"] == DBNull.Value ? null : reader["MaHoiVien"].ToString(),
                            TenHoiVien = reader["TenHoiVien"] == DBNull.Value ? "" : reader["TenHoiVien"].ToString(),
                            TrangThai = reader["TrangThai"].ToString(),
                            TongTien = Convert.ToInt32(reader["TongTien"])
                        };
                    }
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public List<DTOChiTietDonHang> LayChiTietDonHang(string maDonHang)
        {
            List<DTOChiTietDonHang> ds = new List<DTOChiTietDonHang>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = @"SELECT ct.MaChiTiet, ct.MaDonHang, ct.MaSanPham, sp.TenSanPham,
                                      ct.SoLuong, ct.DonGia, ct.YeuCauTuyChinh, ct.TrangThai
                               FROM ChiTietDonHang ct
                               INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                               WHERE ct.MaDonHang = @MaDonHang
                               ORDER BY ct.MaChiTiet";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int stt = 1;
                        while (reader.Read())
                        {
                            ds.Add(new DTOChiTietDonHang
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
                return ds;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool TaoDonHang(DTODonHang dh)
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    if (dh.HinhThuc == "Tại chỗ")
                    {
                        string sqlUpdateBan = @"UPDATE Ban
                                                SET TrangThai = N'Đang phục vụ'
                                                WHERE MaBan = @MaBan AND TrangThai = N'Trống'";
                        using (SqlCommand cmdBan = new SqlCommand(sqlUpdateBan, conn, tran))
                        {
                            cmdBan.Parameters.AddWithValue("@MaBan", dh.MaBan ?? "");
                            if (cmdBan.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Bàn này vừa được sử dụng hoặc không còn ở trạng thái Trống!");
                        }
                    }

                    string maMoi = SinhMaDonHangTrongTran(tran, dh.NgayTao);
                    dh.MaDonHang = maMoi;

                    string sqlInsert = @"INSERT INTO DonHang (MaDonHang, HinhThucPhucVu, TrangThai, ThoiDiemTao, TongTien, MaBan, MaHoiVien, MaNhanVien)
                                         VALUES (@MaDonHang, @HinhThucPhucVu, N'Chưa thanh toán', @ThoiDiemTao, 0, @MaBan, NULL, @MaNhanVien)";
                    using (SqlCommand cmd = new SqlCommand(sqlInsert, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaDonHang", dh.MaDonHang);
                        cmd.Parameters.AddWithValue("@HinhThucPhucVu", dh.HinhThuc);
                        cmd.Parameters.AddWithValue("@ThoiDiemTao", dh.NgayTao);
                        cmd.Parameters.AddWithValue("@MaBan", dh.HinhThuc == "Tại chỗ" ? (object)dh.MaBan : DBNull.Value);
                        cmd.Parameters.AddWithValue("@MaNhanVien", dh.MaNhanVien);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    if (tran.Connection != null) tran.Rollback();
                    throw;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public bool ThemMonVaoDon(string maDonHang, string maSanPham, int soLuong, string yeuCau)
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    KiemTraDonChuaThanhToan(tran, maDonHang);

                    int donGia;
                    string trangThaiSP;
                    using (SqlCommand cmdSP = new SqlCommand(
                        "SELECT DonGia, TrangThai FROM SanPham WHERE MaSanPham = @MaSanPham", conn, tran))
                    {
                        cmdSP.Parameters.AddWithValue("@MaSanPham", maSanPham);
                        using (SqlDataReader r = cmdSP.ExecuteReader())
                        {
                            if (!r.Read())
                                throw new InvalidOperationException("Không tìm thấy sản phẩm trong thực đơn!");
                            donGia = Convert.ToInt32(r["DonGia"]);
                            trangThaiSP = r["TrangThai"].ToString();
                        }
                    }

                    if (trangThaiSP != "Đang kinh doanh")
                        throw new InvalidOperationException("Sản phẩm này đã ngừng kinh doanh, không thể thêm vào đơn!");

                    string ycChuan = (yeuCau ?? "").Trim();
                    object existingId;
                    string sqlFind = @"SELECT TOP 1 MaChiTiet
                                       FROM ChiTietDonHang
                                       WHERE MaDonHang = @MaDonHang
                                         AND MaSanPham = @MaSanPham
                                         AND ISNULL(YeuCauTuyChinh, N'') = @YeuCau
                                         AND ISNULL(TrangThai, N'Chờ pha chế') = N'Chờ pha chế'";
                    using (SqlCommand cmdFind = new SqlCommand(sqlFind, conn, tran))
                    {
                        cmdFind.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmdFind.Parameters.AddWithValue("@MaSanPham", maSanPham);
                        cmdFind.Parameters.AddWithValue("@YeuCau", ycChuan);
                        existingId = cmdFind.ExecuteScalar();
                    }

                    if (existingId != null)
                    {
                        string sqlInc = @"UPDATE ChiTietDonHang
                                          SET SoLuong = SoLuong + @SoLuong
                                          WHERE MaChiTiet = @MaChiTiet";
                        using (SqlCommand cmdInc = new SqlCommand(sqlInc, conn, tran))
                        {
                            cmdInc.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdInc.Parameters.AddWithValue("@MaChiTiet", existingId.ToString());
                            cmdInc.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string maChiTietMoi = SinhMaChiTietTrongTran(tran);
                        string sqlIns = @"INSERT INTO ChiTietDonHang (MaChiTiet, MaDonHang, MaSanPham, SoLuong, DonGia, YeuCauTuyChinh, TrangThai)
                                          VALUES (@MaChiTiet, @MaDonHang, @MaSanPham, @SoLuong, @DonGia, @YeuCau, N'Chờ pha chế')";
                        using (SqlCommand cmdIns = new SqlCommand(sqlIns, conn, tran))
                        {
                            cmdIns.Parameters.AddWithValue("@MaChiTiet", maChiTietMoi);
                            cmdIns.Parameters.AddWithValue("@MaDonHang", maDonHang);
                            cmdIns.Parameters.AddWithValue("@MaSanPham", maSanPham);
                            cmdIns.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdIns.Parameters.AddWithValue("@DonGia", donGia);
                            cmdIns.Parameters.AddWithValue("@YeuCau", ycChuan == "" ? (object)DBNull.Value : ycChuan);
                            cmdIns.ExecuteNonQuery();
                        }
                    }

                    CapNhatTongTienTrongTran(tran, maDonHang);
                    tran.Commit();
                    return true;
                }
                catch
                {
                    if (tran.Connection != null) tran.Rollback();
                    throw;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public bool SuaMonTrongDon(string maChiTiet, string maDonHang, int soLuong, string yeuCau)
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    KiemTraDonChuaThanhToan(tran, maDonHang);
                    KiemTraMonChoPhaChe(tran, maChiTiet, maDonHang);

                    string ycChuan = (yeuCau ?? "").Trim();
                    string sql = @"UPDATE ChiTietDonHang
                                   SET SoLuong = @SoLuong, YeuCauTuyChinh = @YeuCau
                                   WHERE MaChiTiet = @MaChiTiet AND MaDonHang = @MaDonHang";
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmd.Parameters.AddWithValue("@YeuCau", ycChuan == "" ? (object)DBNull.Value : ycChuan);
                        cmd.Parameters.AddWithValue("@MaChiTiet", maChiTiet);
                        cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmd.ExecuteNonQuery();
                    }

                    CapNhatTongTienTrongTran(tran, maDonHang);
                    tran.Commit();
                    return true;
                }
                catch
                {
                    if (tran.Connection != null) tran.Rollback();
                    throw;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public bool XoaMonKhoiDon(string maChiTiet, string maDonHang)
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    KiemTraDonChuaThanhToan(tran, maDonHang);
                    KiemTraMonChoPhaChe(tran, maChiTiet, maDonHang);

                    string sql = "DELETE FROM ChiTietDonHang WHERE MaChiTiet = @MaChiTiet AND MaDonHang = @MaDonHang";
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaChiTiet", maChiTiet);
                        cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmd.ExecuteNonQuery();
                    }

                    CapNhatTongTienTrongTran(tran, maDonHang);
                    tran.Commit();
                    return true;
                }
                catch
                {
                    if (tran.Connection != null) tran.Rollback();
                    throw;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public bool GanHoiVien(string maDonHang, string maHoiVien)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = @"UPDATE DonHang
                               SET MaHoiVien = @MaHoiVien
                               WHERE MaDonHang = @MaDonHang AND TrangThai = N'Chưa thanh toán'";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHoiVien", maHoiVien);
                    cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public bool HuyDonHang(string maDonHang)
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    string maBan = null;
                    string hinhThuc = "";
                    string sqlCheck = @"SELECT HinhThucPhucVu, MaBan, TrangThai
                                        FROM DonHang
                                        WHERE MaDonHang = @MaDonHang";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        using (SqlDataReader r = cmdCheck.ExecuteReader())
                        {
                            if (!r.Read())
                                throw new InvalidOperationException("Không tìm thấy đơn hàng!");
                            if (r["TrangThai"].ToString() != "Chưa thanh toán")
                                throw new InvalidOperationException("Chỉ được hủy đơn hàng chưa thanh toán!");
                            hinhThuc = r["HinhThucPhucVu"] == DBNull.Value ? "" : r["HinhThucPhucVu"].ToString();
                            maBan = r["MaBan"] == DBNull.Value ? null : r["MaBan"].ToString();
                        }
                    }

                    string sqlCancel = @"UPDATE DonHang
                                         SET TrangThai = N'Đã hủy'
                                         WHERE MaDonHang = @MaDonHang AND TrangThai = N'Chưa thanh toán'";
                    using (SqlCommand cmdCancel = new SqlCommand(sqlCancel, conn, tran))
                    {
                        cmdCancel.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmdCancel.ExecuteNonQuery();
                    }

                    if (hinhThuc == "Tại chỗ" && !string.IsNullOrEmpty(maBan))
                    {
                        string sqlFreeTable = @"UPDATE Ban
                                                SET TrangThai = N'Trống'
                                                WHERE MaBan = @MaBan";
                        using (SqlCommand cmdBan = new SqlCommand(sqlFreeTable, conn, tran))
                        {
                            cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                            cmdBan.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    if (tran.Connection != null) tran.Rollback();
                    throw;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        private string SinhMaDonHangTrongTran(SqlTransaction tran, DateTime ngayTao)
        {
            string prefix = "DH" + ngayTao.ToString("yyyyMMdd");
            string sql = @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaDonHang, 11, 5) AS INT)), 0) + 1
                           FROM DonHang WITH (UPDLOCK, HOLDLOCK)
                           WHERE MaDonHang LIKE @Prefix AND LEN(MaDonHang) >= 11";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix + "%");
                int so = Convert.ToInt32(cmd.ExecuteScalar());
                return prefix + so.ToString("000"); // VD: DH20261218001 (13 ký tự <= varchar(15))
            }
        }

        private string SinhMaChiTietTrongTran(SqlTransaction tran)
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaChiTiet, 3, 13) AS INT)), 0) + 1
                           FROM ChiTietDonHang WITH (UPDLOCK, HOLDLOCK)
                           WHERE MaChiTiet LIKE 'CT%'";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                int so = Convert.ToInt32(cmd.ExecuteScalar());
                return "CT" + so.ToString("00000"); // VD: CT00028 (7 ký tự <= varchar(15))
            }
        }

        private void KiemTraDonChuaThanhToan(SqlTransaction tran, string maDonHang)
        {
            string sql = "SELECT TrangThai FROM DonHang WHERE MaDonHang = @MaDonHang";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                object status = cmd.ExecuteScalar();
                if (status == null)
                    throw new InvalidOperationException("Đơn hàng không tồn tại!");
                if (status.ToString() != "Chưa thanh toán")
                    throw new InvalidOperationException("Không thể chỉnh sửa đơn đã thanh toán hoặc đã hủy!");
            }
        }

        private void KiemTraMonChoPhaChe(SqlTransaction tran, string maChiTiet, string maDonHang)
        {
            string sql = "SELECT TrangThai FROM ChiTietDonHang WHERE MaChiTiet = @MaChiTiet AND MaDonHang = @MaDonHang";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaChiTiet", maChiTiet);
                cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                object status = cmd.ExecuteScalar();
                if (status == null)
                    throw new InvalidOperationException("Không tìm thấy dòng món trong đơn hàng!");
                if (status != DBNull.Value && status.ToString() != "Chờ pha chế")
                    throw new InvalidOperationException("Chỉ được sửa/xóa món đang ở trạng thái Chờ pha chế!");
            }
        }

        private void CapNhatTongTienTrongTran(SqlTransaction tran, string maDonHang)
        {
            string sql = @"UPDATE DonHang
                           SET TongTien = ISNULL((
                               SELECT SUM(CAST(SoLuong AS DECIMAL(12, 0)) * DonGia)
                               FROM ChiTietDonHang
                               WHERE MaDonHang = @MaDonHang
                           ), 0)
                           WHERE MaDonHang = @MaDonHang";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                cmd.ExecuteNonQuery();
            }
        }
    }
}