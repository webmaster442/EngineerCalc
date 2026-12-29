namespace DynamicEvaluator.Commands;

public closed class CommandBase : ICommand
{
    public abstract CommandInfo CommandInfo { get; }

    public async Task<CommandResult> ExecuteAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        return await ExecuteInternalAsync(inputTokens, host, cancellationToken);
    }

    protected abstract Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken);
}
