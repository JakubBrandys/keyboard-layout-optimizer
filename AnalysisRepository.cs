namespace KeyboardOptimizer;

public class AnalysisRepository
{
    private readonly List<AnalyzedText> analyses = [];

    public void Add(AnalyzedText analysis)
    {
        throw new NotImplementedException();
    }

    public AnalyzedText GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<AnalyzedText> FindByFileName(string fragment)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<AnalyzedText> FindContaining(string sequence)
    {
        throw new NotImplementedException();
    }

    public long GetTotalCount(string sequence)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<NGramFrequency> GetCombinedFrequencies()
    {
        throw new NotImplementedException();
    }
}
