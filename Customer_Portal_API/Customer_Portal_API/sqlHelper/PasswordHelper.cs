using System.Security.Cryptography;
using System.Text;

namespace Customer_Portal_API.sqlHelper
{
    public static class PasswordHelper
    {
        public static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2")); // hex format
                }
                return builder.ToString();
            }
        }

        // Verify if entered password matches stored hash
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            string enteredHash = ComputeHash(enteredPassword);
            return enteredHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
