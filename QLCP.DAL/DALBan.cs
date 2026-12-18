using QLCP.DTO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLCP.DAL
{
    public class DALBan : DBConnection
    {
        public List<DTOBan> LayBanTheoTrangThai(string trangThai)
        {
            List<DTOBan> ds = new List<DTOBan>();
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                string sql = @"SELECT MaBan, TenBan, TrangThai
                               FROM Ban
                               WHERE TrangThai = @TrangThai
                               ORDER BY TenBan";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ds.Add(new DTOBan
                            {
                                MaBan = reader["MaBan"].ToString(),
                                TenBan = reader["TenBan"].ToString(),
                                TrangThai = reader["TrangThai"].ToString()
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
    }
}