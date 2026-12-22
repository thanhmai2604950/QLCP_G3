using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALPhieuNhapKho : DBConnection
    {
        // ============================================================
        // PHẦN 1: PHIẾU NHẬP KHO (MASTER)
        // ============================================================

        // 1. Lấy toàn bộ danh sách phiếu nhập kho (JOIN NhanVien để lấy thêm HoTen)
        public List<DTOPhieuNhapKho> loadPhieuNhapKho()
        {
            List<DTOPhieuNhapKho> ds = new List<DTOPhieuNhapKho>();
            try
            {
                conn.Open();
                string sql =
                    "SELECT pn.MaPhieuNhap, pn.NgayLap, pn.TrangThai, pn.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuNhapKho pn " +
                    "INNER JOIN NhanVien nv ON pn.MaNhanVien = nv.MaNhanVien " +
                    "ORDER BY pn.MaPhieuNhap DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTOPhieuNhapKho pn = new DTOPhieuNhapKho();
                    pn.MaPhieuNhap = reader["MaPhieuNhap"].ToString();
                    pn.NgayLap = Convert.ToDateTime(reader["NgayLap"]);
                    pn.TrangThai = reader["TrangThai"].ToString();
                    pn.MaNhanVien = reader["MaNhanVien"].ToString();
                    pn.TenNhanVien = reader["TenNhanVien"].ToString();
                    ds.Add(pn);
                }
                reader.Close();
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 2. Tìm kiếm phiếu nhập theo mã phiếu, mã/tên nhân viên hoặc trạng thái
        public List<DTOPhieuNhapKho> timPhieuNhapKho(string tuKhoa)
        {
            List<DTOPhieuNhapKho> ds = new List<DTOPhieuNhapKho>();
            try
            {
                conn.Open();
                string sql =
                    "SELECT pn.MaPhieuNhap, pn.NgayLap, pn.TrangThai, pn.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuNhapKho pn " +
                    "INNER JOIN NhanVien nv ON pn.MaNhanVien = nv.MaNhanVien " +
                    "WHERE pn.MaPhieuNhap LIKE @tuKhoa " +
                    "   OR pn.MaNhanVien LIKE @tuKhoa " +
                    "   OR nv.HoTen LIKE @tuKhoa " +
                    "   OR pn.TrangThai LIKE @tuKhoa " +
                    "ORDER BY pn.MaPhieuNhap DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTOPhieuNhapKho pn = new DTOPhieuNhapKho();
                    pn.MaPhieuNhap = reader["MaPhieuNhap"].ToString();
                    pn.NgayLap = Convert.ToDateTime(reader["NgayLap"]);
                    pn.TrangThai = reader["TrangThai"].ToString();
                    pn.MaNhanVien = reader["MaNhanVien"].ToString();
                    pn.TenNhanVien = reader["TenNhanVien"].ToString();
                    ds.Add(pn);
                }
                reader.Close();
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 3. Lọc danh sách phiếu theo trạng thái ('Chờ xác nhận' / 'Đã xác nhận')
        public List<DTOPhieuNhapKho> locTheoTrangThai(string trangThai)
        {
            List<DTOPhieuNhapKho> ds = new List<DTOPhieuNhapKho>();
            try
            {
                conn.Open();
                string sql =
                    "SELECT pn.MaPhieuNhap, pn.NgayLap, pn.TrangThai, pn.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuNhapKho pn " +
                    "INNER JOIN NhanVien nv ON pn.MaNhanVien = nv.MaNhanVien " +
                    "WHERE pn.TrangThai = @TrangThai " +
                    "ORDER BY pn.MaPhieuNhap DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTOPhieuNhapKho pn = new DTOPhieuNhapKho();
                    pn.MaPhieuNhap = reader["MaPhieuNhap"].ToString();
                    pn.NgayLap = Convert.ToDateTime(reader["NgayLap"]);
                    pn.TrangThai = reader["TrangThai"].ToString();
                    pn.MaNhanVien = reader["MaNhanVien"].ToString();
                    pn.TenNhanVien = reader["TenNhanVien"].ToString();
                    ds.Add(pn);
                }
                reader.Close();
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 4. Lấy danh sách nhân viên đổ vào ComboBox
        public DataTable loadNhanVien()
        {
            try
            {
                conn.Open();
                string sql = "SELECT MaNhanVien, HoTen, (MaNhanVien + N' - ' + HoTen) AS HienThi FROM NhanVien ORDER BY MaNhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 5. Lấy trạng thái hiện tại của 1 phiếu nhập
        public string layTrangThaiPhieu(string maPhieuNhap)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TrangThai FROM PhieuNhapKho WHERE MaPhieuNhap = @MaPhieuNhap", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? null : kq.ToString();
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 6. Kiểm tra mã phiếu nhập đã tồn tại chưa
        public bool tonTaiMaPhieu(string maPhieuNhap)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM PhieuNhapKho WHERE MaPhieuNhap = @MaPhieuNhap", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                int dem = Convert.ToInt32(cmd.ExecuteScalar());
                return dem > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 7. Lấy mã phiếu lớn nhất trong ngày (VD tiền tố "PN20261218")
        public string layMaPhieuLonNhatTrongNgay(string tienToNgay)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 MaPhieuNhap FROM PhieuNhapKho " +
                    "WHERE MaPhieuNhap LIKE @TienTo " +
                    "ORDER BY MaPhieuNhap DESC", conn);
                cmd.Parameters.AddWithValue("@TienTo", tienToNgay + "%");
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? null : kq.ToString();
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 8. Thêm phiếu nhập kho mới
        public bool themPhieuNhapKho(DTOPhieuNhapKho pn)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PhieuNhapKho (MaPhieuNhap, NgayLap, TrangThai, MaNhanVien) " +
                    "VALUES (@MaPhieuNhap, @NgayLap, @TrangThai, @MaNhanVien)", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", pn.MaPhieuNhap);
                cmd.Parameters.AddWithValue("@NgayLap", pn.NgayLap);
                cmd.Parameters.AddWithValue("@TrangThai", pn.TrangThai);
                cmd.Parameters.AddWithValue("@MaNhanVien", pn.MaNhanVien);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 9. Sửa ngày lập và nhân viên của phiếu nhập (khi đang Chờ xác nhận)
        public bool suaPhieuNhapKho(DTOPhieuNhapKho pn)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PhieuNhapKho SET NgayLap = @NgayLap, MaNhanVien = @MaNhanVien " +
                    "WHERE MaPhieuNhap = @MaPhieuNhap", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", pn.MaPhieuNhap);
                cmd.Parameters.AddWithValue("@NgayLap", pn.NgayLap);
                cmd.Parameters.AddWithValue("@MaNhanVien", pn.MaNhanVien);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 10. Xóa phiếu nhập kho (dùng Transaction: xóa chi tiết trước, rồi xóa phiếu để không vướng khóa ngoại)
        public bool xoaPhieuNhapKho(string maPhieuNhap)
        {
            SqlTransaction tran = null;
            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                SqlCommand cmdXoaCT = new SqlCommand(
                    "DELETE FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap", conn, tran);
                cmdXoaCT.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                cmdXoaCT.ExecuteNonQuery();

                SqlCommand cmdXoaPN = new SqlCommand(
                    "DELETE FROM PhieuNhapKho WHERE MaPhieuNhap = @MaPhieuNhap", conn, tran);
                cmdXoaPN.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                int kq = cmdXoaPN.ExecuteNonQuery();

                tran.Commit();
                return kq > 0;
            }
            catch (Exception)
            {
                if (tran != null) tran.Rollback();
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 11. Xác nhận phiếu nhập (dùng Transaction: cộng SoLuongNhap vào NguyenVatLieu.SoLuongTon + đổi trạng thái)
        public bool xacNhanPhieuNhap(string maPhieuNhap)
        {
            SqlTransaction tran = null;
            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                // Cộng dồn số lượng nhập vào tồn kho của từng nguyên vật liệu trong phiếu
                SqlCommand cmdCongTon = new SqlCommand(
                    "UPDATE nvl " +
                    "SET nvl.SoLuongTon = nvl.SoLuongTon + ct.SoLuongNhap " +
                    "FROM NguyenVatLieu nvl " +
                    "INNER JOIN ChiTietPhieuNhap ct ON nvl.MaNguyenVatLieu = ct.MaNguyenVatLieu " +
                    "WHERE ct.MaPhieuNhap = @MaPhieuNhap", conn, tran);
                cmdCongTon.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                cmdCongTon.ExecuteNonQuery();

                // Đổi trạng thái phiếu sang 'Đã xác nhận'
                SqlCommand cmdDoiTT = new SqlCommand(
                    "UPDATE PhieuNhapKho SET TrangThai = N'Đã xác nhận' " +
                    "WHERE MaPhieuNhap = @MaPhieuNhap AND TrangThai = N'Chờ xác nhận'", conn, tran);
                cmdDoiTT.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                int kq = cmdDoiTT.ExecuteNonQuery();

                tran.Commit();
                return kq > 0;
            }
            catch (Exception)
            {
                if (tran != null) tran.Rollback();
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ============================================================
        // PHẦN 2: CHI TIẾT PHIẾU NHẬP (DETAIL)
        // ============================================================

        // 12. Lấy danh sách chi tiết nguyên vật liệu của 1 phiếu nhập
        public List<DTOChiTietPhieuNhap> loadChiTietPhieuNhap(string maPhieuNhap)
        {
            List<DTOChiTietPhieuNhap> ds = new List<DTOChiTietPhieuNhap>();
            try
            {
                conn.Open();
                string sql =
                    "SELECT ct.MaPhieuNhap, ct.MaNguyenVatLieu, nvl.TenNguyenVatLieu, nvl.DonViTinh, ct.SoLuongNhap " +
                    "FROM ChiTietPhieuNhap ct " +
                    "INNER JOIN NguyenVatLieu nvl ON ct.MaNguyenVatLieu = nvl.MaNguyenVatLieu " +
                    "WHERE ct.MaPhieuNhap = @MaPhieuNhap " +
                    "ORDER BY ct.MaNguyenVatLieu";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTOChiTietPhieuNhap ct = new DTOChiTietPhieuNhap();
                    ct.MaPhieuNhap = reader["MaPhieuNhap"].ToString();
                    ct.MaNguyenVatLieu = reader["MaNguyenVatLieu"].ToString();
                    ct.TenNguyenVatLieu = reader["TenNguyenVatLieu"].ToString();
                    ct.DonViTinh = reader["DonViTinh"].ToString();
                    ct.SoLuongNhap = Convert.ToDecimal(reader["SoLuongNhap"]);
                    ds.Add(ct);
                }
                reader.Close();
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 13. Kiểm tra nguyên vật liệu đã tồn tại trong phiếu nhập chưa (khóa chính kép)
        public bool tonTaiChiTiet(string maPhieuNhap, string maNguyenVatLieu)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM ChiTietPhieuNhap " +
                    "WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", maNguyenVatLieu);
                int dem = Convert.ToInt32(cmd.ExecuteScalar());
                return dem > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 14. Thêm 1 dòng chi tiết nguyên vật liệu vào phiếu
        public bool themChiTietPhieuNhap(DTOChiTietPhieuNhap ct)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaNguyenVatLieu, SoLuongNhap) " +
                    "VALUES (@MaPhieuNhap, @MaNguyenVatLieu, @SoLuongNhap)", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", ct.MaPhieuNhap);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", ct.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@SoLuongNhap", ct.SoLuongNhap);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 15. Sửa số lượng nhập của 1 dòng chi tiết
        public bool suaChiTietPhieuNhap(DTOChiTietPhieuNhap ct)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ChiTietPhieuNhap SET SoLuongNhap = @SoLuongNhap " +
                    "WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", ct.MaPhieuNhap);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", ct.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@SoLuongNhap", ct.SoLuongNhap);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 16. Xóa 1 dòng chi tiết khỏi phiếu nhập
        public bool xoaChiTietPhieuNhap(string maPhieuNhap, string maNguyenVatLieu)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ChiTietPhieuNhap " +
                    "WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", maNguyenVatLieu);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}

