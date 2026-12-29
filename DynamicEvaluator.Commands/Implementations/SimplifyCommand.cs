namespace DynamicEvaluator.Commands.Implementations;

internal sealed class SimplifyCommand : ExpressionCommandBase<SimplifyCommand.Settings>
{
    internal sealed class Settings : ExpressionSettings
    {
    }

    public SimplifyCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Simplifies the given expression",
            Arguments = new ArgumentInfo[]
            {
                new ArgumentInfo
                {
                    Name = "<expression>",
                    Description = "The expression to simplify",
                    IsOptional = false
                }
            }
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override async Task ProcessExpressionAsync(IExpression expression, Settings settings, ICommandHost host, CancellationToken cancellationToken)
    {
        IExpression simplified = expression
            .SimplifyAdvanced();

        await host.Renderer.RenderLatexAsync(simplified.ToLatex());
    }
}
