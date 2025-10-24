using System;
using System.Security.Cryptography;
using System.Text;

namespace EduLog.Security
{
    public static class Hashing
    {
        /// <summary>
   /// Hashes a password using SHA256
        /// </summary>
   public static string HashPassword(string password)
      {
            using (SHA256 sha256 = SHA256.Create())
            {
   byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
   StringBuilder builder = new StringBuilder();
         foreach (byte b in bytes)
         {
         builder.Append(b.ToString("X2"));
 }
              return builder.ToString();
      }
        }

        /// <summary>
        /// Verifies a password against a hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
      {
   string hashedPassword = HashPassword(password);
     return hashedPassword.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
