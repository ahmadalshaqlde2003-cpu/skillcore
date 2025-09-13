using System.Security.Cryptography;
using System.Text;

namespace SkillOva.Api.Services
{
    public static class CodeGenerator
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // بدون O/0/I/1

        public static string Generate7()
        {
            var bytes = RandomNumberGenerator.GetBytes(7);
            var sb = new StringBuilder(7);
            foreach (var b in bytes) sb.Append(Alphabet[b % Alphabet.Length]);
            return sb.ToString();
        }
    }
}
