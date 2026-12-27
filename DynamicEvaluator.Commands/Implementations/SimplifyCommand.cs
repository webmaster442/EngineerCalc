namespace DynamicEvaluator.Commands.Implementations;

internal sealed class SimplifyCommand : ExpressionCommandBase<SimplifyCommand.Settings>
{
    internal sealed class Settings : ExpressionSettings
    {
    }

    protected override async Task ProcessExpressionAsync(IExpression expression, Settings settings, ICommandHost host, CancellationToken cancellationToken)
    {
        IExpression simplified = expression
            .SimplifyAdvanced();

        await host.Renderer.RenderLatexAsync(simplified.ToLatex());
    }
}
