namespace DynamicEvaluator.Commands.Implementations;

internal abstract class ExpressionCommandBase<TSettings> : CommandBase<TSettings>
    where TSettings: ExpressionCommandBase<TSettings>.ExpressionSettings, new()
{
    internal class ExpressionSettings : SettingsBase
    {
        public string? Expression { get; set; } = null;

        public override void Parse(IArgumentParser argumentParser)
        {
            Expression = argumentParser.GetArgument(0);
        }

        public override bool TryValidate(IList<string> errors)
        {
            if (string.IsNullOrWhiteSpace(Expression))
                errors.Add("Expression cannot be empty");

            return errors.Count == 0;
        }
    }

    protected override async Task<CommandResult> ExecuteInternalAsync(TSettings settings, ICommandHost host, CancellationToken cancellationToken)
    {
        try
        {
            IExpression expression = host.Parse(settings.Expression!);

            await ProcessExpressionAsync(expression, settings, host, cancellationToken);

            return CommandResult.SuccessResult;

        }
        catch (Exception ex)
        {
            return new CommandResult.Error($"Error: {ex.Message}");
        }
    }

    protected abstract Task ProcessExpressionAsync(IExpression expression, TSettings settings, ICommandHost host, CancellationToken cancellationToken);
}
