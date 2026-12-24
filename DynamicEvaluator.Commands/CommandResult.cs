namespace DynamicEvaluator.Commands;

public readonly union CommandResult(CommandResult.Success, CommandResult.Error)
{
    public record class Success();

    public record class Error(string Message);

    public static readonly Success SuccessResult = new();
}
