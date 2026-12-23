using System.Security.Cryptography;
using System.Text;

namespace FYPTracker.Helpers
{
    internal class PasswordHasher
    {
        public static byte[] Hash(string salt, string password)
        {
            string combined = salt + password;

            byte[] input = Encoding.Unicode.GetBytes(combined);

            return SHA256.HashData(input);
        }
    }
}