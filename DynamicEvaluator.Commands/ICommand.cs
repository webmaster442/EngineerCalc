namespace DynamicEvaluator.Commands;

public interface ICommand
{
    CommandInfo CommandInfo { get; }
    Task<CommandResult> ExecuteAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken);
}
