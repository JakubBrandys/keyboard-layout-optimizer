namespace KeyboardOptimizer;

public class KeyAssignment
{
    public string KeyId { get; set; } = string.Empty;
    public char Character { get; set; }
    public double Row { get; set; }
    public double Column { get; set; }
    public string Hand { get; set; } = string.Empty;
    public string Finger { get; set; } = string.Empty;
    public double PressEffort { get; set; }
    public bool IsFixed { get; set; }
}
