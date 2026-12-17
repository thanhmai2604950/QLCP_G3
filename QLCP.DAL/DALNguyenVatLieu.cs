using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLCP.DTO;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALNguyenVatLieu : DBConnection
    {
        // 1. Lấy toàn bộ danh sách nguyên vật liệu
        public List<DTONguyenVatLieu> loadNguyenVatLieu()
        {
            List<DTONguyenVatLieu> ds = new List<DTONguyenVatLieu>();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNguyenVatLieu, TenNguyenVatLieu, DonViTinh, SoLuongTon FROM NguyenVatLieu", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTONguyenVatLieu nvl = new DTONguyenVatLieu();
                    nvl.MaNguyenVatLieu = reader["MaNguyenVatLieu"].ToString();
                    nvl.TenNguyenVatLieu = reader["TenNguyenVatLieu"].ToString();
                    nvl.DonViTinh = reader["DonViTinh"].ToString();
                    nvl.SoLuongTon = Convert.ToDecimal(reader["SoLuongTon"]);
                    ds.Add(nvl);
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
                conn.Close();
            }
        }

        // 2. Tìm kiếm nguyên vật liệu theo mã hoặc tên
        public List<DTONguyenVatLieu> timNguyenVatLieu(string tuKhoa)
        {
            List<DTONguyenVatLieu> ds = new List<DTONguyenVatLieu>();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                     "SELECT MaNguyenVatLieu, TenNguyenVatLieu, DonViTinh, SoLuongTon FROM NguyenVatLieu " +
                     "WHERE MaNguyenVatLieu LIKE @tuKhoa " +
                     "OR TenNguyenVatLieu LIKE @tuKhoa " +
                     "OR DonViTinh LIKE @tuKhoa " +
                     "OR CAST(SoLuongTon AS NVARCHAR(50)) LIKE @tuKhoa", conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DTONguyenVatLieu nvl = new DTONguyenVatLieu();
                    nvl.MaNguyenVatLieu = reader["MaNguyenVatLieu"].ToString();
                    nvl.TenNguyenVatLieu = reader["TenNguyenVatLieu"].ToString();
                    nvl.DonViTinh = reader["DonViTinh"].ToString();
                    nvl.SoLuongTon = Convert.ToDecimal(reader["SoLuongTon"]);
                    ds.Add(nvl);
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
                conn.Close();
            }
        }

        // 3. Thêm nguyên vật liệu mới
        public bool themNguyenVatLieu(DTONguyenVatLieu nvl)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NguyenVatLieu (MaNguyenVatLieu, TenNguyenVatLieu, DonViTinh, SoLuongTon) " +
                    "VALUES (@MaNguyenVatLieu, @TenNguyenVatLieu, @DonViTinh, @SoLuongTon)", conn);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", nvl.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@TenNguyenVatLieu", nvl.TenNguyenVatLieu);
                cmd.Parameters.AddWithValue("@DonViTinh", nvl.DonViTinh);
                cmd.Parameters.AddWithValue("@SoLuongTon", nvl.SoLuongTon);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        // 4. Sửa thông tin nguyên vật liệu
        public bool suaNguyenVatLieu(DTONguyenVatLieu nvl)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE NguyenVatLieu SET TenNguyenVatLieu=@TenNguyenVatLieu, DonViTinh=@DonViTinh, SoLuongTon=@SoLuongTon " +
                    "WHERE MaNguyenVatLieu=@MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", nvl.MaNguyenVatLieu);
                cmd.Parameters.AddWithValue("@TenNguyenVatLieu", nvl.TenNguyenVatLieu);
                cmd.Parameters.AddWithValue("@DonViTinh", nvl.DonViTinh);
                cmd.Parameters.AddWithValue("@SoLuongTon", nvl.SoLuongTon);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        // 5. Xóa nguyên vật liệu theo mã
        public bool xoaNguyenVatLieu(string maNVL)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM NguyenVatLieu WHERE MaNguyenVatLieu=@MaNguyenVatLieu", conn);
                cmd.Parameters.AddWithValue("@MaNguyenVatLieu", maNVL);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}