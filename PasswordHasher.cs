using System;
using System.Security.Cryptography;

namespace DayCareCenter
{
    // Stores passwords as "iterations.salt.hash" (PBKDF2 with SHA-256), so the real password is never saved.
    public static class PasswordHasher
    {
        private const int Iterations = 600000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            byte[] hash = Derive(password, salt, Iterations);
            return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string stored)
        {
            string[] parts = stored.Split('.');
            int iterations;
            if (parts.Length != 3 || !int.TryParse(parts[0], out iterations))
                return false;

            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Derive(password, Convert.FromBase64String(parts[1]), iterations);

            // Compare every byte so the time taken does not reveal how much matched.
            int difference = expected.Length ^ actual.Length;
            for (int i = 0; i < expected.Length && i < actual.Length; i++)
                difference |= expected[i] ^ actual[i];
            return difference == 0;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(HashSize);
        }
    }
}
