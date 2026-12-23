using System.Configuration;
using System.Data.SqlClient;

namespace FYPTracker.DAL
{
    internal class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["FYPDb"].ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}