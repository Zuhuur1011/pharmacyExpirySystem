using System.Data.SQLite;

namespace pharmacyExpirySystem.Database
{
    public class DbHelper
    {
        private static readonly string connectionString = "Data Source=pharmacy.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}