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

    private static readonly Dictionary<char, char> LetterSlotFixes = new() { ['0'] = 'O', ['1'] = 'I', ['8'] = 'B', ['L'] = 'I', ['Q'] = 'O', ['D'] = 'O' };
    private static readonly Dictionary<char, char> DigitSlotFixes = new() { ['O'] = '0', ['I'] = '1', ['B'] = '8', ['L'] = '1', ['Q'] = '0', ['D'] = '0', ['S'] = '5', ['Z'] = '2', ['G'] = '6' };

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

        if (text.Length == 8)
        {
            var fixedText = FixByPosition(text);
            if (IsValid(fixedText)) return new NormalizedPlate(fixedText, true);

            var reordered = ReorderSquarePlate(text);
            if (IsValid(reordered)) return new NormalizedPlate(reordered, true);

            return new NormalizedPlate(text, false);
        }

        if (FindSinglePlateInside(text) is { } found) return new NormalizedPlate(found, true);

        return new NormalizedPlate(text, false);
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

    private static string FixByPosition(string text)
    {
        var chars = text.ToCharArray();
        for (var i = 0; i < 8; i++)
        {
            var map = i is >= 2 and <= 5 ? DigitSlotFixes : LetterSlotFixes;
            chars[i] = map.GetValueOrDefault(chars[i], chars[i]);
        }
        return new string(chars);
    }

    private static string ReorderSquarePlate(string lettersThenDigits) =>
        lettersThenDigits[..2] + lettersThenDigits[4..] + lettersThenDigits[2..4];

    private static string? FindSinglePlateInside(string text)
    {
        if (text.Length is <= 8 or > 12) return null;

        var matches = Enumerable.Range(0, text.Length - 7)
            .Select(i => text.Substring(i, 8))
            .Where(IsValid)
            .Distinct()
            .ToList();
        return matches.Count == 1 ? matches[0] : null;
    }
}
