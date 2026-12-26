using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ZhongMode;

public sealed record CedictEntry(
    string Traditional,
    string Simplified,
    string Pinyin,
    IReadOnlyList<string> Meanings);

public sealed record DictionarySearchResult(
    string Hanzi,
    string Pinyin,
    string Meaning);

public sealed class CedictDictionary
{
    private static readonly Regex EntryPattern = new(
        @"^(?<traditional>\S+)\s+(?<simplified>\S+)\s+\[(?<pinyin>[^\]]+)\]\s+(?<definitions>.+)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly List<CedictEntry> _entries = [];
    private readonly Dictionary<string, List<CedictEntry>> _byChinese = new(StringComparer.Ordinal);
    private int _maximumIndexedHanziLength;

    public CedictDictionary(string filePath)
    {
        using var reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        while (reader.ReadLine() is { } line)
        {
            var match = EntryPattern.Match(line);
            if (!match.Success)
                continue;

            var meanings = match.Groups["definitions"].Value
                .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (meanings.Length == 0)
                continue;

            var entry = new CedictEntry(
                match.Groups["traditional"].Value,
                match.Groups["simplified"].Value,
                match.Groups["pinyin"].Value,
                meanings);
            _entries.Add(entry);
            AddIndex(entry.Simplified, entry);
            if (!string.Equals(entry.Traditional, entry.Simplified, StringComparison.Ordinal))
                AddIndex(entry.Traditional, entry);
        }
    }

    public IReadOnlyList<DictionarySearchResult> Search(string query, int maximumResults = 10)
    {
        var trimmedQuery = query.Trim();
        if (trimmedQuery.Length == 0 || maximumResults <= 0)
            return [];

        if (_byChinese.TryGetValue(trimmedQuery, out var exactMatches))
            return FormatResults(exactMatches, maximumResults);

        if (ContainsChineseCharacter(trimmedQuery))
        {
            var chineseMatches = _entries.Where(entry =>
                entry.Simplified.Contains(trimmedQuery, StringComparison.Ordinal) ||
                entry.Traditional.Contains(trimmedQuery, StringComparison.Ordinal));
            return FormatResults(chineseMatches, maximumResults);
        }

        var normalizedQuery = NormalizeForSearch(trimmedQuery);
        if (normalizedQuery.Length == 0)
            return [];

        var matches = _entries
            .Select(entry => (Entry: entry, Score: GetSearchScore(entry, trimmedQuery, normalizedQuery)))
            .Where(match => match.Score >= 0)
            .OrderBy(match => match.Score)
            .Select(match => match.Entry);

        return FormatResults(matches, maximumResults);
    }

    public SentenceAnalysisResult AnalyzeSentence(string sentence)
    {
        var segments = new List<SentenceAnalysisSegment>();
        var pinyin = new StringBuilder();
        var previousWasPunctuation = false;

        for (var index = 0; index < sentence.Length;)
        {
            var current = sentence[index];
            if (char.IsWhiteSpace(current))
            {
                index++;
                continue;
            }

            if (IsChineseCharacter(current))
            {
                var matchLength = 0;
                List<CedictEntry>? matches = null;
                var maximumLength = Math.Min(_maximumIndexedHanziLength, sentence.Length - index);
                for (var length = maximumLength; length > 0; length--)
                {
                    var candidate = sentence.Substring(index, length);
                    if (_byChinese.TryGetValue(candidate, out matches))
                    {
                        matchLength = length;
                        break;
                    }
                }

                if (matchLength == 0)
                {
                    matchLength = 1;
                    var unknown = sentence.Substring(index, matchLength);
                    segments.Add(new SentenceAnalysisSegment(unknown, unknown, string.Empty, false));
                    AppendSentencePinyin(pinyin, unknown, previousWasPunctuation);
                    previousWasPunctuation = false;
                }
                else
                {
                    var result = FormatResults(matches!, 1)[0];
                    segments.Add(new SentenceAnalysisSegment(result.Hanzi, result.Pinyin, result.Meaning, true));
                    AppendSentencePinyin(pinyin, result.Pinyin, previousWasPunctuation);
                    previousWasPunctuation = false;
                }

                index += matchLength;
                continue;
            }

            var normalizedCharacter = NormalizePunctuation(current);
            pinyin.Append(normalizedCharacter);
            previousWasPunctuation = char.IsPunctuation(normalizedCharacter);
            index++;
        }

        var formattedPinyin = pinyin.ToString().Trim();
        if (formattedPinyin.Length > 0 && char.IsLower(formattedPinyin[0]))
            formattedPinyin = char.ToUpperInvariant(formattedPinyin[0]) + formattedPinyin[1..];

        return new SentenceAnalysisResult(formattedPinyin, segments);
    }

    private void AddIndex(string hanzi, CedictEntry entry)
    {
        if (!_byChinese.TryGetValue(hanzi, out var entries))
        {
            entries = [];
            _byChinese.Add(hanzi, entries);
        }

        entries.Add(entry);
        _maximumIndexedHanziLength = Math.Max(_maximumIndexedHanziLength, hanzi.Length);
    }

    private static IReadOnlyList<DictionarySearchResult> FormatResults(
        IEnumerable<CedictEntry> entries,
        int maximumResults)
    {
        return entries
            .GroupBy(entry => (entry.Simplified, entry.Pinyin))
            .Take(maximumResults)
            .Select(group => new DictionarySearchResult(
                group.Key.Simplified,
                PinyinFormatter.FormatWord(group.Key.Pinyin),
                string.Join("; ", group.SelectMany(entry => entry.Meanings).Distinct(StringComparer.OrdinalIgnoreCase))))
            .ToList();
    }

    private static int GetSearchScore(CedictEntry entry, string query, string normalizedQuery)
    {
        var score = int.MaxValue;
        foreach (var meaning in entry.Meanings)
        {
            if (string.Equals(meaning, query, StringComparison.OrdinalIgnoreCase))
                score = Math.Min(score, 0);
            else if (meaning.StartsWith(query, StringComparison.OrdinalIgnoreCase))
                score = Math.Min(score, 1);
            else if (meaning.Contains(query, StringComparison.OrdinalIgnoreCase))
                score = Math.Min(score, 2);
        }

        var normalizedPinyin = NormalizeForSearch(entry.Pinyin);
        if (string.Equals(normalizedPinyin, normalizedQuery, StringComparison.Ordinal))
            score = Math.Min(score, 3);
        else if (normalizedPinyin.StartsWith(normalizedQuery, StringComparison.Ordinal))
            score = Math.Min(score, 4);
        else if (normalizedPinyin.Contains(normalizedQuery, StringComparison.Ordinal))
            score = Math.Min(score, 5);

        return score == int.MaxValue ? -1 : score;
    }

    private static void AppendSentencePinyin(StringBuilder output, string text, bool previousWasPunctuation)
    {
        if (output.Length > 0 && !char.IsWhiteSpace(output[^1]) &&
            (previousWasPunctuation || char.IsLetter(output[^1])))
        {
            output.Append(' ');
        }

        output.Append(text);
    }

    private static char NormalizePunctuation(char character) => character switch
    {
        '\uFF0C' => ',',
        '\u3002' => '.',
        '\uFF1A' => ':',
        '\uFF1B' => ';',
        '\uFF1F' => '?',
        '\uFF01' => '!',
        '\uFF08' => '(',
        '\uFF09' => ')',
        '\u300C' or '\u300E' => '\u201C',
        '\u300D' or '\u300F' => '\u201D',
        '\u3001' => ',',
        _ => character
    };

    private static bool ContainsChineseCharacter(string value) => value.Any(IsChineseCharacter);

    private static bool IsChineseCharacter(char character) =>
        character is >= '\u3400' and <= '\u4DBF' or
            >= '\u4E00' and <= '\u9FFF' or
            >= '\uF900' and <= '\uFAFF';

    private static string NormalizeForSearch(string value)
    {
        var decomposed = value
            .Replace("\u00FC", "v", StringComparison.OrdinalIgnoreCase)
            .Replace("u:", "v", StringComparison.OrdinalIgnoreCase)
            .Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark &&
                !char.IsWhiteSpace(character) && character != '\'' && !char.IsDigit(character))
            {
                result.Append(char.ToLowerInvariant(character));
            }
        }

        return result.ToString();
    }
}
