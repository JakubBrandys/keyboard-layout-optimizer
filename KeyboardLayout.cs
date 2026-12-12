namespace KeyboardOptimizer;

public class KeyboardLayout
{
    public string Name { get; set; } = string.Empty;
    public IReadOnlyList<KeyAssignment> Keys { get; set; } = [];

    public KeyAssignment GetKey(char character)
    {
        throw new NotImplementedException();
    }

    public void SwapCharacters(string firstKeyId, string secondKeyId)
    {
        throw new NotImplementedException();
    }

    public KeyboardLayout Clone()
    {
        throw new NotImplementedException();
    }

    public string ToText()
    {
        throw new NotImplementedException();
    }
}
