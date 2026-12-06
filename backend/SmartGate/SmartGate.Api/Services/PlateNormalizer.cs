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

    private static readonly Dictionary<char, char> DigitToLetter = new() { ['0'] = 'O', ['1'] = 'I', ['8'] = 'B' };
    private static readonly Dictionary<char, char> LetterToDigit = new() { ['O'] = '0', ['I'] = '1', ['B'] = '8' };

    public const string PlateLetters = "ABCEHIKMOPTX";

    [GeneratedRegex("^[" + PlateLetters + "]{2}[0-9]{4}[" + PlateLetters + "]{2}$")]
    private static partial Regex StandardPlate();

    public NormalizedPlate Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new NormalizedPlate("", false);

        var sb = new StringBuilder(raw.Length);
        foreach (var ch in raw.ToUpperInvariant())
        {
            if (!char.IsLetterOrDigit(ch)) continue;
            sb.Append(CyrillicToLatin.GetValueOrDefault(ch, ch));
        }
        var text = sb.ToString();

        // The blue "UA" strip is often read as part of the text; 'U' is never a plate letter, so it's safe to drop.
        if (text.Length > 8 && text.StartsWith("UA")) text = text[2..];

        if (text.Length == 8)
        {
            var chars = text.ToCharArray();
            for (var i = 0; i < 8; i++)
            {
                var map = i is >= 2 and <= 5 ? LetterToDigit : DigitToLetter;
                chars[i] = map.GetValueOrDefault(chars[i], chars[i]);
            }
            text = new string(chars);
        }

        return new NormalizedPlate(text, StandardPlate().IsMatch(text));
    }
}
