namespace KeyboardOptimizer;

public class AnalysisProgressEventArgs : EventArgs
{
    public Guid AnalysisId { get; set; }
    public string SourcePath { get; set; } = string.Empty;
    public long CharactersRead { get; set; }
}
