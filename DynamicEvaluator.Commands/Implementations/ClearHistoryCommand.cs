namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ClearHistoryCommand : CommandBase
{
    public ClearHistoryCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Clears the command history.",
            Arguments = Array.Empty<ArgumentInfo>(),
        };
    }
    public override CommandInfo CommandInfo { get; }

    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        await host.Renderer.RenderFrondendCommand(FrontendCommand.ClearHistory);
        return CommandResult.SuccessResult;
    }
}
