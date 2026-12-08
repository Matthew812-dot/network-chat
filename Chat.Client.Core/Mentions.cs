using System.Text.RegularExpressions;

namespace Chat.Client.Core;

public static class Mentions
{
    public static bool Contains(string? text, string? userName)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(userName))
            return false;

        const string nameCharacters = @"\p{L}\p{M}\p{N}_";
        string pattern = $@"(?<![{nameCharacters}@])@{Regex.Escape(userName.Trim())}(?![{nameCharacters}])";
        return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
}
