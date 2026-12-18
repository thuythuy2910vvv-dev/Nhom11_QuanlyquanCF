
using System;
using System.Data.SqlClient;

namespace Nhom11_QuanlyquanCF.Class
{
    public class Database
    {
        // Chuoi ket noi SQL Server
        public static string connectionString =
            @"Data Source=DESKTOP-BUOESTU\SQLEXPRESS01;Initial Catalog=Quancaphe_V2;Integrated Security=True;Encrypt=False";

        // Ham tao ket noi
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }


        public static bool KiemTraKetNoi()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
