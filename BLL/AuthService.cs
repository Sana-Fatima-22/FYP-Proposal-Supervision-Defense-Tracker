using System;
using System.Data;
using System.Data.SqlClient;
using FYPTracker.DAL;
using FYPTracker.Helpers;

namespace FYPTracker.BLL
{
    internal class AuthService
    {
        public static bool Login(string username, string password)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT Salt, PasswordHash
                    FROM dbo.Users
                    WHERE Username = @Username
                    AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Username",
                        SqlDbType.NVarChar).Value = username;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string salt = reader["Salt"].ToString();

                            byte[] storedHash =
                                (byte[])reader["PasswordHash"];

                            byte[] enteredHash =
                                PasswordHasher.Hash(salt, password);

                            return System.Security.Cryptography
                                .CryptographicOperations
                                .FixedTimeEquals(storedHash, enteredHash);
                        }
                    }
                }
            }

            return false;
        }
    }
}