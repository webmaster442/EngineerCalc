namespace DynamicEvaluator.Commands;

public sealed class Table
{
    public required string[] Headers { get; init; }
    public List<string[]> Rows { get; } = new();
}
