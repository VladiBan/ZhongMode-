using System.Text;
using System.Text.RegularExpressions;

namespace ZhongMode;

public static class PinyinFormatter
{
    private static readonly Regex SyllablePattern = new(
        @"[\p{L}\u00DC\u00FCVv:]+[1-5]?",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string Format(string pinyin) =>
        SyllablePattern.Replace(pinyin, FormatSyllable).Normalize(NormalizationForm.FormC);

    public static string FormatWord(string pinyin) =>
        string.Concat(Format(pinyin).Where(character => !char.IsWhiteSpace(character)));

    private static string FormatSyllable(Match match)
    {
        var syllable = match.Value
            .Replace("u:", "\u00FC", StringComparison.OrdinalIgnoreCase)
            .Replace('v', '\u00FC')
            .Replace('V', '\u00DC');
        var tone = 0;
        if (syllable[^1] is >= '1' and <= '5')
        {
            tone = syllable[^1] - '0';
            syllable = syllable[..^1];
        }

        if (tone is < 1 or > 4)
            return syllable;

        var vowelIndex = FindToneVowel(syllable);
        if (vowelIndex < 0)
            return syllable;

        return syllable[..vowelIndex] +
               GetToneVowel(syllable[vowelIndex], tone) +
               syllable[(vowelIndex + 1)..];
    }

    private static int FindToneVowel(string syllable)
    {
        var aIndex = syllable.IndexOfAny(['a', 'A']);
        if (aIndex >= 0)
            return aIndex;

        var eIndex = syllable.IndexOfAny(['e', 'E']);
        if (eIndex >= 0)
            return eIndex;

        var ouIndex = syllable.IndexOf("ou", StringComparison.OrdinalIgnoreCase);
        if (ouIndex >= 0)
            return ouIndex;

        for (var index = syllable.Length - 1; index >= 0; index--)
        {
            if ("iIoOuU\u00FC\u00DC".Contains(syllable[index]))
                return index;
        }

        return -1;
    }

    private static char GetToneVowel(char vowel, int tone)
    {
        const string lowerVowels = "aeiou\u00FC";
        const string upperVowels = "AEIOU\u00DC";
        const string firstTone = "\u0101\u0113\u012B\u014D\u016B\u01D6";
        const string secondTone = "\u00E1\u00E9\u00ED\u00F3\u00FA\u01D8";
        const string thirdTone = "\u01CE\u011B\u01D0\u01D2\u01D4\u01DA";
        const string fourthTone = "\u00E0\u00E8\u00EC\u00F2\u00F9\u01DC";
        var vowels = char.IsUpper(vowel) ? upperVowels : lowerVowels;
        var index = vowels.IndexOf(vowel);
        if (index < 0)
            return vowel;

        var marks = tone switch
        {
            1 => firstTone,
            2 => secondTone,
            3 => thirdTone,
            _ => fourthTone
        };
        var marked = marks[index];
        return char.IsUpper(vowel) ? char.ToUpperInvariant(marked) : marked;
    }
}
