using System.Configuration;
using System.Data.SqlClient;

namespace kargo
{
    internal static class DbConfig
    {
        private static readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
            ?? @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True;";

        public static string ConnectionString => _connectionString;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}