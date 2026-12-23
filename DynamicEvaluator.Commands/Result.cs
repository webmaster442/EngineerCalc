namespace DynamicEvaluator.Commands;

public readonly union Result(Result.Success, Result.Error)
{
    public record class Success();

    public record class Error(string Message);
}
