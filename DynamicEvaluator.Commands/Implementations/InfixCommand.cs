namespace DynamicEvaluator.Commands.Implementations;

public sealed class InfixCommand : CommandBase
{
    public InfixCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Switches the parser to infix mode.",
            Arguments = Array.Empty<ArgumentInfo>(),
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        host.Session.ParseMode = ParseMode.Infix;
        return Task.FromResult<CommandResult>(CommandResult.SuccessResult);
    }
}
