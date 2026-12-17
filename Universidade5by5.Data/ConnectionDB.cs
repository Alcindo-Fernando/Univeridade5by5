using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string connectionString = "Data Source=179.108.107.183;" +
            "User ID=interacao;" +
            "Password=SqlServer@2026;" +
            "TrustServerCertificate=True;" +
            "Database = Matricula_Alcindo;"; 

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
