namespace ZhongMode;

public sealed record SentenceAnalysisResult(
    string Pinyin,
    IReadOnlyList<SentenceAnalysisSegment> Segments);

public sealed record SentenceAnalysisSegment(
    string Hanzi,
    string Pinyin,
    string Meaning,
    bool IsRecognized,
    bool IsSaved = false)
{
    public bool CanSave => IsRecognized && !IsSaved;

    public string SaveButtonText => IsSaved ? "✓ Saved" : "Save word";
}
