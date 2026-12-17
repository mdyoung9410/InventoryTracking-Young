using System.Data.SqlClient;

namespace InventoryTracking
{
    internal static class Database
    {
        public const string ConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryTrackingDB;Integrated Security=True";

        public static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
