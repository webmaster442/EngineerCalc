namespace DynamicEvaluator.Commands.Implementations;

internal sealed class VersionCommand : CommandBase
{
    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        await host.Renderer.WriteLineAsync(host.Version.ToString());
        return CommandResult.SuccessResult;
    }
}
