namespace KeyboardOptimizer;

public class TextAnalyzer
{
    // Docelowo analiza zgłosi postęp co 1000 odczytanych znaków.
    public event EventHandler<AnalysisProgressEventArgs>? ProgressChanged;

    public AnalyzedText Analyze(StreamReader reader, string sourcePath)
    {
        throw new NotImplementedException();
    }

    private List<NGramFrequency> CountNGrams(string content, int length)
    {
        throw new NotImplementedException();
    }

    private void RaiseProgressChanged(AnalysisProgressEventArgs args)
    {
        ProgressChanged?.Invoke(this, args);
    }
}
