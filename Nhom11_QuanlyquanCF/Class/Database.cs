
using System.Data.SqlClient;

namespace Nhom11_QuanlyquanCF.Class
{
	public class Database
	{
		// Chuoi ket noi SQL Server
		public static string connectionString =
            @"Data Source=localhost;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True;Encrypt=False";

		// Ham tao ket noi
		public static SqlConnection GetConnection()
		{
			return new SqlConnection(connectionString);
		}

	}
}
