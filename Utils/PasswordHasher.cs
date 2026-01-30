using System;
using System.Security.Cryptography;
using System.Text;

namespace PhanMemQuanLyNhaTro.UI.Utils
{
    public static class PasswordHasher
    {
        // Salt 16 bytes
        public static byte[] CreateSalt(int size = 16)
        {
            var salt = new byte[size];
            RandomNumberGenerator.Fill(salt);
            return salt;
        }

        // Hash = SHA256( salt + UTF8(password) ) => 32 bytes
        public static byte[] Hash(string password, byte[] salt)
        {
            if (password == null) password = "";
            using var sha = SHA256.Create();

            var pw = Encoding.UTF8.GetBytes(password);
            var data = new byte[salt.Length + pw.Length];
            Buffer.BlockCopy(salt, 0, data, 0, salt.Length);
            Buffer.BlockCopy(pw, 0, data, salt.Length, pw.Length);

            return sha.ComputeHash(data);
        }

        public static bool Verify(string password, byte[] salt, byte[] expectedHash)
        {
            var actual = Hash(password, salt);
            return CryptographicOperations.FixedTimeEquals(actual, expectedHash);
        }
    }
}
