namespace KeyboardOptimizer;

public class KeyboardLayoutOptimizer
{
    public double SingleKeyWeight { get; set; }
    public double BigramWeight { get; set; }
    public double TrigramWeight { get; set; }

    public KeyboardLayout Optimize(IReadOnlyList<NGramFrequency> frequencies, KeyboardLayout initialLayout)
    {
        throw new NotImplementedException();
    }

    public double EvaluateCost(IReadOnlyList<NGramFrequency> frequencies, KeyboardLayout layout)
    {
        throw new NotImplementedException();
    }

    private double GetSingleKeyCost(char character, KeyboardLayout layout)
    {
        throw new NotImplementedException();
    }

    private double GetBigramCost(string sequence, KeyboardLayout layout)
    {
        throw new NotImplementedException();
    }

    private double GetTrigramCost(string sequence, KeyboardLayout layout)
    {
        throw new NotImplementedException();
    }
}
