namespace DynamicEvaluator.Commands;

public interface ICommand
{
    Task<CommandResult> ExecuteAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken);
}
