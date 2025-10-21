using System.Data.SqlClient;

namespace LAB05_1.DAL
{
    public static class DBConnection
    {
        private static readonly string connectionString =
            @"Data Source=LAPTOP-J1Q2HGTO\SQLEXPRESS;Initial Catalog=StudentManagement;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
