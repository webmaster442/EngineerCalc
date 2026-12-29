namespace DynamicEvaluator.Commands;

public sealed record class ArgumentInfo
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public bool IsOptional { get; init; }
}
