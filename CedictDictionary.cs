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
        if (trimmedQuery.Length == 0)
            return [];

        if (_byChinese.TryGetValue(trimmedQuery, out var exactMatches))
            return FormatResults(exactMatches, maximumResults);

        var normalizedQuery = NormalizeForSearch(trimmedQuery);
        if (normalizedQuery.Length == 0)
            return [];

        var matches = _entries.Where(entry =>
                NormalizeForSearch(entry.Pinyin).Contains(normalizedQuery, StringComparison.Ordinal) ||
                entry.Meanings.Any(meaning => meaning.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase)))
            .Take(maximumResults * 4)
            .ToList();

        return FormatResults(matches, maximumResults);
    }

    private void AddIndex(string hanzi, CedictEntry entry)
    {
        if (!_byChinese.TryGetValue(hanzi, out var entries))
        {
            entries = [];
            _byChinese.Add(hanzi, entries);
        }

        entries.Add(entry);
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
                group.Key.Pinyin,
                string.Join("; ", group.SelectMany(entry => entry.Meanings).Distinct(StringComparer.OrdinalIgnoreCase))))
            .ToList();
    }

    private static string NormalizeForSearch(string value)
    {
        var decomposed = value
            .Replace("?", "v", StringComparison.OrdinalIgnoreCase)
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
