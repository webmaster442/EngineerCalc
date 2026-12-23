namespace DynamicEvaluator.Commands;

public abstract class CommandBase : ICommand
{
    public async Task<Result> ExecuteAsync(IEnumerable<string> inputTokens, IRenderer output, CancellationToken cancellationToken)
    {
        return await ExecuteInternalAsync(inputTokens, output, cancellationToken);
    }

    protected abstract Task<Result> ExecuteInternalAsync(IEnumerable<string> inputTokens, IRenderer output, CancellationToken cancellationToken);
}
