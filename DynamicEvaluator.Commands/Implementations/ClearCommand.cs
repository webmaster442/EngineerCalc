namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ClearCommand : CommandBase
{
    public ClearCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Clears the console screen.",
            Arguments = Array.Empty<ArgumentInfo>(),
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        await host.Renderer.RenderFrondendCommand(FrontendCommand.ClearScreen);
        return CommandResult.SuccessResult;
    }
}
