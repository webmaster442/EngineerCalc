namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ClearCommand : CommandBase
{
    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        await host.Renderer.ClearAsync();
        return CommandResult.SuccessResult;
    }
}
