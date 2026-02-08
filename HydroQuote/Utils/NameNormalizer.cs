using System.Text.RegularExpressions;

namespace HydroQuote.Utils
{
    public static class NameNormalizer
    {
        public static string Normalize(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";

            var normalized = name.Trim().ToLowerInvariant();

            // usuwa wielokrotne spacje
            normalized = Regex.Replace(normalized, @"\s+", " ");

            return normalized;
        }
    }
}
