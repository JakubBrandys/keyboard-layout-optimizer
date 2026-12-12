namespace KeyboardOptimizer;

public class ApplicationController
{
    private readonly TextAnalyzer textAnalyzer = new();
    private readonly AnalysisRepository analysisRepository = new();
    private readonly TextFileService textFileService = new();
    private readonly KeyboardLayoutOptimizer keyboardLayoutOptimizer = new();

    public ApplicationController()
    {
        textAnalyzer.ProgressChanged += OnProgressChanged;
    }

    public AnalyzedText AnalyzeFile(string path)
    {
        throw new NotImplementedException();
    }

    public KeyboardLayout OptimizeLayout(KeyboardLayout initialLayout)
    {
        throw new NotImplementedException();
    }

    public void SaveLayout(KeyboardLayout layout, string outputPath)
    {
        throw new NotImplementedException();
    }

    private void OnProgressChanged(object? sender, AnalysisProgressEventArgs args)
    {
        throw new NotImplementedException();
    }
}
