namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ClearCommand : CommandBase
{
    protected override async Task<Result> ExecuteInternalAsync(IEnumerable<string> inputTokens, IRenderer output, CancellationToken cancellationToken)
    {
        await output.ClearAsync();
        return new Result.Success();
    }
}
