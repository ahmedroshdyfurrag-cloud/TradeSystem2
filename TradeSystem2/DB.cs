using System.Data.SqlClient;

namespace TradeSystem2
{
    /// <summary>
    /// Database connection class for AccountingDB
    /// Provides connection to existing AccountingDB database
    /// </summary>
    public static class DB
    {
        // Connection String for AccountingDB database
        // غيّر Server name إذا كنت تستخدم instance مختلف
        private static string connectionString =
    "Server=ROSHDY\\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;";

        // إذا كنت تستخدم SQL Server Authentication، استخدم هذا بدلاً من السطر أعلاه:
        // private static string connectionString = 
        //     "Server=.;Database=AccountingDB;User Id=sa;Password=YourPassword;";

        /// <summary>
        /// Gets a new SQL connection to AccountingDB
        /// </summary>
        /// <returns>SqlConnection object</returns>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        /// <summary>
        /// Gets the connection string
        /// </summary>
        public static string ConnectionString
        {
            get { return connectionString; }
        }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the database name
        /// </summary>
        public static string DatabaseName
        {
            get { return "AccountingDB"; }
        }
    }
}
