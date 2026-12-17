using System;
using System.Security.Cryptography;

namespace InventoryTracking
{
    public static class PasswordManager
    {
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, 100000))
            {
                byte[] hash = derive.GetBytes(32);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool CheckPassword(string password, string stored)
        {
            string[] pieces = stored.Split(':');
            if (pieces.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(pieces[0]);
                byte[] savedHash = Convert.FromBase64String(pieces[1]);
                using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, 100000))
                {
                    byte[] testHash = derive.GetBytes(32);
                    if (testHash.Length != savedHash.Length)
                    {
                        return false;
                    }
                    int difference = 0;
                    for (int i = 0; i < testHash.Length; i++)
                    {
                        difference |= testHash[i] ^ savedHash[i];
                    }
                    return difference == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
