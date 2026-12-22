using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALPhieuXuatKho : DBConnection
    {
        // Hàm phụ đọc 1 dòng dữ liệu PhieuXuatKho từ SqlDataReader
        private DTOPhieuXuatKho DocPhieuXuat(SqlDataReader reader)
        {
            DTOPhieuXuatKho px = new DTOPhieuXuatKho();
            px.MaPhieuXuat = reader["MaPhieuXuat"].ToString();
            px.NgayLap = Convert.ToDateTime(reader["NgayLap"]);
            px.LoaiXuat = reader["LoaiXuat"] == DBNull.Value ? "" : reader["LoaiXuat"].ToString();
            px.LyDo = reader["LyDo"] == DBNull.Value ? "" : reader["LyDo"].ToString();
            px.TrangThai = reader["TrangThai"].ToString();
            px.MaNhanVien = reader["MaNhanVien"].ToString();
            px.TenNhanVien = reader["TenNhanVien"].ToString();
            return px;
        }

        // ============================================================
        // PHẦN 1: PHIẾU XUẤT KHO (MASTER)
        // ============================================================

        // 1. Lấy toàn bộ danh sách phiếu xuất kho (JOIN NhanVien lấy thêm HoTen)
        public List<DTOPhieuXuatKho> loadPhieuXuatKho()
        {
            List<DTOPhieuXuatKho> ds = new List<DTOPhieuXuatKho>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql =
                    "SELECT px.MaPhieuXuat, px.NgayLap, px.LoaiXuat, px.LyDo, px.TrangThai, px.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuXuatKho px " +
                    "INNER JOIN NhanVien nv ON px.MaNhanVien = nv.MaNhanVien " +
                    "ORDER BY px.MaPhieuXuat DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(DocPhieuXuat(reader));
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

        // 2. Tìm kiếm phiếu xuất theo mã phiếu, mã/tên nhân viên, loại xuất, lý do hoặc trạng thái
        public List<DTOPhieuXuatKho> timPhieuXuatKho(string tuKhoa)
        {
            List<DTOPhieuXuatKho> ds = new List<DTOPhieuXuatKho>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql =
                    "SELECT px.MaPhieuXuat, px.NgayLap, px.LoaiXuat, px.LyDo, px.TrangThai, px.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuXuatKho px " +
                    "INNER JOIN NhanVien nv ON px.MaNhanVien = nv.MaNhanVien " +
                    "WHERE px.MaPhieuXuat LIKE @tuKhoa " +
                    "   OR px.MaNhanVien LIKE @tuKhoa " +
                    "   OR nv.HoTen LIKE @tuKhoa " +
                    "   OR px.LoaiXuat LIKE @tuKhoa " +
                    "   OR ISNULL(px.LyDo, N'') LIKE @tuKhoa " +
                    "   OR px.TrangThai LIKE @tuKhoa " +
                    "ORDER BY px.MaPhieuXuat DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(DocPhieuXuat(reader));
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

        // 3. Lọc danh sách phiếu xuất theo Trạng thái và/hoặc Loại xuất
        public List<DTOPhieuXuatKho> locPhieuXuatKho(string trangThai, string loaiXuat)
        {
            List<DTOPhieuXuatKho> ds = new List<DTOPhieuXuatKho>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql =
                    "SELECT px.MaPhieuXuat, px.NgayLap, px.LoaiXuat, px.LyDo, px.TrangThai, px.MaNhanVien, nv.HoTen AS TenNhanVien " +
                    "FROM PhieuXuatKho px " +
                    "INNER JOIN NhanVien nv ON px.MaNhanVien = nv.MaNhanVien " +
                    "WHERE 1 = 1 ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(trangThai))
                {
                    sql += " AND px.TrangThai = @TrangThai ";
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                }

                if (!string.IsNullOrEmpty(loaiXuat))
                {
                    sql += " AND px.LoaiXuat = @LoaiXuat ";
                    cmd.Parameters.AddWithValue("@LoaiXuat", loaiXuat);
                }

                sql += " ORDER BY px.MaPhieuXuat DESC";
                cmd.CommandText = sql;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(DocPhieuXuat(reader));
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
                if (conn.State == ConnectionState.Closed) conn.Open();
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

        // 5. Lấy trạng thái hiện tại của 1 phiếu xuất
        public string layTrangThaiPhieu(string maPhieuXuat)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TrangThai FROM PhieuXuatKho WHERE MaPhieuXuat = @MaPhieuXuat", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? null : kq.ToString();
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 6. Kiểm tra mã phiếu xuất đã tồn tại chưa
        public bool tonTaiMaPhieu(string maPhieuXuat)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM PhieuXuatKho WHERE MaPhieuXuat = @MaPhieuXuat", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                int dem = Convert.ToInt32(cmd.ExecuteScalar());
                return dem > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 7. Lấy mã phiếu lớn nhất trong ngày (VD tiền tố "PX20261222")
        public string layMaPhieuLonNhatTrongNgay(string tienToNgay)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 MaPhieuXuat FROM PhieuXuatKho " +
                    "WHERE MaPhieuXuat LIKE @TienTo " +
                    "ORDER BY MaPhieuXuat DESC", conn);
                cmd.Parameters.AddWithValue("@TienTo", tienToNgay + "%");
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? null : kq.ToString();
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 8. Thêm phiếu xuất kho mới
        public bool themPhieuXuatKho(DTOPhieuXuatKho px)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PhieuXuatKho (MaPhieuXuat, NgayLap, LoaiXuat, LyDo, TrangThai, MaNhanVien) " +
                    "VALUES (@MaPhieuXuat, @NgayLap, @LoaiXuat, @LyDo, @TrangThai, @MaNhanVien)", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", px.MaPhieuXuat);
                cmd.Parameters.AddWithValue("@NgayLap", px.NgayLap);
                cmd.Parameters.AddWithValue("@LoaiXuat", px.LoaiXuat);
                cmd.Parameters.AddWithValue("@LyDo",
                    string.IsNullOrWhiteSpace(px.LyDo) ? (object)DBNull.Value : px.LyDo);
                cmd.Parameters.AddWithValue("@TrangThai", px.TrangThai);
                cmd.Parameters.AddWithValue("@MaNhanVien", px.MaNhanVien);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 9. Sửa thông tin phiếu xuất (ngày lập, loại xuất, lý do, nhân viên) khi đang Chờ xác nhận
        public bool suaPhieuXuatKho(DTOPhieuXuatKho px)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PhieuXuatKho " +
                    "SET NgayLap = @NgayLap, LoaiXuat = @LoaiXuat, LyDo = @LyDo, MaNhanVien = @MaNhanVien " +
                    "WHERE MaPhieuXuat = @MaPhieuXuat", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", px.MaPhieuXuat);
                cmd.Parameters.AddWithValue("@NgayLap", px.NgayLap);
                cmd.Parameters.AddWithValue("@LoaiXuat", px.LoaiXuat);
                cmd.Parameters.AddWithValue("@LyDo",
                    string.IsNullOrWhiteSpace(px.LyDo) ? (object)DBNull.Value : px.LyDo);
                cmd.Parameters.AddWithValue("@MaNhanVien", px.MaNhanVien);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 10. Xóa phiếu xuất kho (Transaction: xóa chi tiết trước rồi mới xóa phiếu để không vướng khóa ngoại)
        public bool xoaPhieuXuatKho(string maPhieuXuat)
        {
            SqlTransaction tran = null;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                tran = conn.BeginTransaction();

                SqlCommand cmdXoaCT = new SqlCommand(
                    "DELETE FROM ChiTietPhieuXuat WHERE MaPhieuXuat = @MaPhieuXuat", conn, tran);
                cmdXoaCT.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                cmdXoaCT.ExecuteNonQuery();

                SqlCommand cmdXoaPX = new SqlCommand(
                    "DELETE FROM PhieuXuatKho WHERE MaPhieuXuat = @MaPhieuXuat", conn, tran);
                cmdXoaPX.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                int kq = cmdXoaPX.ExecuteNonQuery();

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

        // 11. Xác nhận phiếu xuất (Transaction: kiểm tra tồn kho + trừ SoLuongXuat khỏi SoLuongTon + đổi trạng thái)
        public bool xacNhanPhieuXuat(string maPhieuXuat)
        {
            SqlTransaction tran = null;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                tran = conn.BeginTransaction();

                // Kiểm tra lại trong transaction: có dòng nào vượt tồn kho không
                SqlCommand cmdKiemTraTon = new SqlCommand(
                    "SELECT COUNT(*) " +
                    "FROM ChiTietPhieuXuat ct " +
                    "INNER JOIN NguyenVatLieu nvl ON ct.MaNguyenVatLieu = nvl.MaNguyenVatLieu " +
                    "WHERE ct.MaPhieuXuat = @MaPhieuXuat AND ct.SoLuongXuat > nvl.SoLuongTon", conn, tran);
                cmdKiemTraTon.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                int soDongThieu = Convert.ToInt32(cmdKiemTraTon.ExecuteScalar());
                if (soDongThieu > 0)
                {
                    tran.Rollback();
                    return false;
                }

                // Trừ số lượng xuất khỏi tồn kho của từng nguyên vật liệu trong phiếu
                SqlCommand cmdTruTon = new SqlCommand(
                    "UPDATE nvl " +
                    "SET nvl.SoLuongTon = nvl.SoLuongTon - ct.SoLuongXuat " +
                    "FROM NguyenVatLieu nvl " +
                    "INNER JOIN ChiTietPhieuXuat ct ON nvl.MaNguyenVatLieu = ct.MaNguyenVatLieu " +
                    "WHERE ct.MaPhieuXuat = @MaPhieuXuat", conn, tran);
                cmdTruTon.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                cmdTruTon.ExecuteNonQuery();

                // Đổi trạng thái phiếu sang 'Đã xác nhận'
                SqlCommand cmdDoiTT = new SqlCommand(
                    "UPDATE PhieuXuatKho SET TrangThai = N'Đã xác nhận' " +
                    "WHERE MaPhieuXuat = @MaPhieuXuat AND TrangThai = N'Chờ xác nhận'", conn, tran);
                cmdDoiTT.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                int kq = cmdDoiTT.ExecuteNonQuery();

                if (kq > 0)
                {
                    tran.Commit();
                    return true;
                }
                else
                {
                    tran.Rollback();
                    return false;
                }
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
        // PHẦN 2: CHI TIẾT PHIẾU XUẤT (DETAIL)
        // ============================================================

        // 12. Lấy danh sách chi tiết nguyên vật liệu của 1 phiếu xuất (kèm ĐVT và Tồn hiện tại)
        public List<DTOChiTietPhieuXuat> loadChiTietPhieuXuat(string maPhieuXuat)
        {
            List<DTOChiTietPhieuXuat> ds = new List<DTOChiTietPhieuXuat>();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql =
                    "SELECT ct.MaPhieuXuat, ct.MaNguyenVatLieu, nvl.TenNguyenVatLieu, nvl.DonViTinh, nvl.SoLuongTon, ct.SoLuongXuat " +
                    "FROM ChiTietPhieuXuat ct " +
                    "INNER JOIN NguyenVatLieu nvl ON ct.MaNguyenVatLieu = nvl.MaNguyenVatLieu " +
                    "WHERE ct.MaPhieuXuat = @MaPhieuXuat " +
                    "ORDER BY ct.MaNguyenVatLieu";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTOChiTietPhieuXuat ct = new DTOChiTietPhieuXuat();
                    ct.MaPhieuXuat = reader["MaPhieuXuat"].ToString();
                    ct.MaNguyenVatLieu = reader["MaNguyenVatLieu"].ToString();
                    ct.TenNguyenVatLieu = reader["TenNguyenVatLieu"].ToString();
                    ct.DonViTinh = reader["DonViTinh"].ToString();
                    ct.SoLuongTon = Convert.ToDecimal(reader["SoLuongTon"]);
                    ct.SoLuongXuat = Convert.ToDecimal(reader["SoLuongXuat"]);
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

        // 13. Kiểm tra nguyên vật liệu đã tồn tại trong phiếu xuất chưa (khóa chính kép)
        public bool tonTaiChiTiet(string maPhieuXuat, string maNguyenVatLieu)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM ChiTietPhieuXuat " +
                    "WHERE MaPhieuXuat = @MaPhieuXuat AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", maNguyenVatLieu);
                int dem = Convert.ToInt32(cmd.ExecuteScalar());
                return dem > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 14. Lấy số lượng tồn hiện tại của 1 nguyên vật liệu để BLL kiểm tra SoLuongXuat <= SoLuongTon
        public decimal? laySoLuongTon(string maNguyenVatLieu)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT SoLuongTon FROM NguyenVatLieu WHERE MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", maNguyenVatLieu);
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? (decimal?)null : Convert.ToDecimal(kq);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 15. Thêm 1 dòng chi tiết nguyên vật liệu vào phiếu xuất
        public bool themChiTietPhieuXuat(DTOChiTietPhieuXuat ct)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ChiTietPhieuXuat (MaPhieuXuat, MaNguyenVatLieu, SoLuongXuat) " +
                    "VALUES (@MaPhieuXuat, @MaNguyenVatLieu, @SoLuongXuat)", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", ct.MaPhieuXuat);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", ct.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@SoLuongXuat", ct.SoLuongXuat);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 16. Sửa số lượng xuất của 1 dòng chi tiết
        public bool suaChiTietPhieuXuat(DTOChiTietPhieuXuat ct)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ChiTietPhieuXuat SET SoLuongXuat = @SoLuongXuat " +
                    "WHERE MaPhieuXuat = @MaPhieuXuat AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", ct.MaPhieuXuat);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", ct.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@SoLuongXuat", ct.SoLuongXuat);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // 17. Xóa 1 dòng chi tiết khỏi phiếu xuất
        public bool xoaChiTietPhieuXuat(string maPhieuXuat, string maNguyenVatLieu)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ChiTietPhieuXuat " +
                    "WHERE MaPhieuXuat = @MaPhieuXuat AND MaNguyenVatLieu = @MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaPhieuXuat", maPhieuXuat);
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