using System.Security.Cryptography;

namespace UniversityManagementSystem.Application.Common
{
    public static class TemporaryPassword
    {
        // Look-alike characters (0/O, 1/l/I) are left out because an Admin has to read this out loud.
        private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        private const string Lower = "abcdefghijkmnopqrstuvwxyz";
        private const string Digits = "23456789";
        private const string Symbols = "!@#$%*?";

        public static string Generate(int length = 14)
        {
            length = Math.Max(length, 8);
            var all = Upper + Lower + Digits + Symbols;

            // One of each kind first, so the password always meets the rules.
            var chars = new List<char>
            {
                Pick(Upper), Pick(Lower), Pick(Digits), Pick(Symbols)
            };

            while (chars.Count < length)
                chars.Add(Pick(all));

            // Shuffle, so the guaranteed characters are not always at the front.
            for (var i = chars.Count - 1; i > 0; i--)
            {
                var j = RandomNumberGenerator.GetInt32(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars.ToArray());
        }

        private static char Pick(string source) =>
            source[RandomNumberGenerator.GetInt32(source.Length)];
    }
}