using QLCP.DTO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALLoaiSanPham : DBConnection
    {
        public List<DTOLoaiSanPham> loadLoaiSanPham()
        {
            List<DTOLoaiSanPham> ds = new List<DTOLoaiSanPham>();
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiSanPham ORDER BY MaLoai", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ds.Add(new DTOLoaiSanPham
                        {
                            MaLoai = reader["MaLoai"].ToString(),
                            TenLoai = reader["TenLoai"].ToString()
                        });
                    }
                }
                return ds;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}