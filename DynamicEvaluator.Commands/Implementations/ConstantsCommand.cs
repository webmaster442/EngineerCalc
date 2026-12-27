namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ConstantsCommand : CommandBase
{
    protected override async Task<CommandResult> ExecuteInternalAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        Table table = new Table
        {
            Headers = ["Name", "Value", "Type"]
        };
        foreach (var variable in host.Session.Variables.Constants())
        {
            table.Rows.Add(
            [
                variable.Key,
                variable.Value.ToString(),
                variable.Value.TypeState.ToString()
            ]);
        }
        await host.Renderer.WriteTableAsync(table);
        return CommandResult.SuccessResult;
    }
}
