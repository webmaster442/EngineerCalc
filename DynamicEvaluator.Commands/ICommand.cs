namespace DynamicEvaluator.Commands;

public interface ICommand
{
    Task<Result> ExecuteAsync(IEnumerable<string> inputTokens, IRenderer output, CancellationToken cancellationToken);
}
