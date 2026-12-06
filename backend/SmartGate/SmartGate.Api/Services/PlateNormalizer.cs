using System.Text;
using System.Text.RegularExpressions;

namespace SmartGate.Api.Services;

public record NormalizedPlate(string Text, bool IsValidFormat);

public partial class PlateNormalizer
{
    private static readonly Dictionary<char, char> CyrillicToLatin = new()
    {
        ['А'] = 'A', ['В'] = 'B', ['Е'] = 'E', ['І'] = 'I', ['К'] = 'K', ['М'] = 'M',
        ['Н'] = 'H', ['О'] = 'O', ['Р'] = 'P', ['С'] = 'C', ['Т'] = 'T', ['Х'] = 'X',
    };

    public const string PlateLetters = "ABCEHIKMOPTX";

    [GeneratedRegex("^[" + PlateLetters + "]{2}[0-9]{4}[" + PlateLetters + "]{2}$")]
    private static partial Regex StandardPlate();

    public NormalizedPlate NormalizeTyped(string? typed)
    {
        var text = Clean(typed);
        return new NormalizedPlate(text, IsValid(text));
    }

    public NormalizedPlate NormalizeOcr(string? raw)
    {
        // The blue "UA" strip is often read as part of the text; 'U' is never a plate letter, so it's safe to drop.
        var text = Clean(raw).Replace("UA", "");
        return new NormalizedPlate(text, IsValid(text));
    }

    private static string Clean(string? text)
    {
        var sb = new StringBuilder();
        foreach (var ch in (text ?? "").ToUpperInvariant())
        {
            if (!char.IsLetterOrDigit(ch)) continue;
            sb.Append(CyrillicToLatin.GetValueOrDefault(ch, ch));
        }
        return sb.ToString();
    }

    private static bool IsValid(string text) => StandardPlate().IsMatch(text);
}
