
using System.Security.Cryptography;

namespace PhoenixFly.Api.Services.Security
{
    public static class TemporaryPasswordGenerator
    {
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Digits = "0123456789";
        private const string SpecialCharacters = "!@#$%&*";

        private const int PasswordLength = 16;

        public static string Generate()
        {
            string allCharacters =
                Uppercase + Lowercase + Digits + SpecialCharacters;

            var password = new List<char>
            {
                GetRandomCharacter(Uppercase),
                GetRandomCharacter(Lowercase),
                GetRandomCharacter(Digits),
                GetRandomCharacter(SpecialCharacters)
            };

            while (password.Count < PasswordLength)
            {
                password.Add(GetRandomCharacter(allCharacters));
            }

            // Shuffle the password characters.
            for (int i = password.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);

                (password[i], password[j]) = (password[j], password[i]);
            }

            return new string(password.ToArray());
        }

        private static char GetRandomCharacter(string characters)
        {
            int index = RandomNumberGenerator.GetInt32(characters.Length);

            return characters[index];
        }
    }
}
