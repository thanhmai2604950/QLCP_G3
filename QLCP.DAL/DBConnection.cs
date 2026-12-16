
using Microsoft.Data.SqlClient;
using System.Data;

namespace QLCP.DAL
{
    public class DBConnection
    {
        protected SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True;Trust Server Certificate=True");
    }
}
