namespace DynamicEvaluator.Commands.Implementations;

public sealed class PostfixCommand : CommandBase
{
    protected override Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        host.Session.ParseMode = ParseMode.Postfix;
        return Task.FromResult<CommandResult>(CommandResult.SuccessResult);
    }
}
