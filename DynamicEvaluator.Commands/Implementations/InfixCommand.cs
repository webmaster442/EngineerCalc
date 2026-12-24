namespace DynamicEvaluator.Commands.Implementations;

public sealed class InfixCommand : CommandBase
{
    protected override Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        host.Session.ParseMode = ParseMode.Infix;
        return Task.FromResult<CommandResult>(CommandResult.SuccessResult);
    }
}
