namespace DynamicEvaluator.Commands.Implementations;

public sealed class PostfixCommand : CommandBase
{
    public PostfixCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Switches the parser to postfix (RPN) mode.",
            Arguments = Array.Empty<ArgumentInfo>(),
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        host.Session.ParseMode = ParseMode.Postfix;
        return Task.FromResult<CommandResult>(CommandResult.SuccessResult);
    }
}
