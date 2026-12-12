namespace KeyboardOptimizer;

public class AnalyzedText
{
    public Guid Id { get; set; }
    public string SourcePath { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset AnalyzedAt { get; set; }
    public long TotalCharacters { get; set; }
    public IReadOnlyList<NGramFrequency> Frequencies { get; set; } = [];

    public long GetCount(string sequence)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<NGramFrequency> GetFrequencies(int length)
    {
        throw new NotImplementedException();
    }
}
