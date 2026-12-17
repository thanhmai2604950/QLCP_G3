using System.Data.SqlClient;

namespace QLCP.DAL
{
    // Chuỗi kết nối dùng chung, khai báo một chỗ duy nhất.
    // Các lớp DAL khác kế thừa lớp này để dùng conn
    public class DBConnection
    {
        protected SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCP;Integrated Security=True");
    }
}