using System;
using System.Security.Cryptography;
using System.Text;

namespace DteAffiliation.Helper
{
    public static class SecurityHelper
    {
        public const int SaltSize = 16; // 128-bit

        // Used during REGISTER / FORGOT PASSWORD
        public static void CreatePasswordHash(
            string password,
            out byte[] salt,
            out byte[] hash)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            // Generate random salt
            salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // 🔐 Use UTF-8 consistently
            byte[] pwdBytes = Encoding.UTF8.GetBytes(password);

            byte[] combined = new byte[salt.Length + pwdBytes.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(pwdBytes, 0, combined, salt.Length, pwdBytes.Length);

            using (var sha = SHA256.Create())
            {
                hash = sha.ComputeHash(combined); // 32 bytes
            }
        }

        // Used during LOGIN
        public static byte[] ComputeHash(string password, byte[] salt)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));
            if (salt == null)
                throw new ArgumentNullException(nameof(salt));

            byte[] pwdBytes = Encoding.UTF8.GetBytes(password);

            byte[] combined = new byte[salt.Length + pwdBytes.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(pwdBytes, 0, combined, salt.Length, pwdBytes.Length);

            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(combined);
            }
        }
    }
}
