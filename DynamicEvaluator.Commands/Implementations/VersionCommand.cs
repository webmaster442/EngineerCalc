namespace DynamicEvaluator.Commands.Implementations;

internal sealed class VersionCommand : CommandBase
{
    public VersionCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Displays the version of the application.",
            Arguments = Array.Empty<ArgumentInfo>(),
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        await host.Renderer.WriteLineAsync(host.Version.ToString());
        return CommandResult.SuccessResult;
    }
}
