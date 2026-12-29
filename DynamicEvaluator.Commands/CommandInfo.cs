namespace DynamicEvaluator.Commands;

public sealed record class CommandInfo
{
    public required string Description { get; init; }
    public required ArgumentInfo[] Arguments { get; init; }
}
