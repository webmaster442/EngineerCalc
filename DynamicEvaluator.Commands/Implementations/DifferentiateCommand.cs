namespace DynamicEvaluator.Commands.Implementations;

internal sealed class DifferentiateCommand : ExpressionCommandBase<DifferentiateCommand.Settings>
{
    internal sealed class Settings : ExpressionSettings
    {
        public string? ByVariable { get; set; } = null;

        public override void Parse(IArgumentParser argumentParser)
        {
            base.Parse(argumentParser);
            ByVariable = argumentParser.GetArgument(1);
        }

        public override bool TryValidate(IList<string> errors)
        {
            base.TryValidate(errors);

            if (string.IsNullOrWhiteSpace(ByVariable))
                errors.Add("Variable to differentiate by cannot be empty");

            return errors.Count == 0;
        }
    }

    public override CommandInfo CommandInfo { get; }

    public DifferentiateCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Differentiates the given expression with respect to the specified variable",
            Arguments = new ArgumentInfo[]
            {
                new ArgumentInfo
                {
                    Name = "<expression>",
                    Description = "The expression to differentiate",
                    IsOptional = false
                },
                new ArgumentInfo
                {
                    Name = "<variable>",
                    Description = "The variable to differentiate by",
                    IsOptional = false
                }
            }
        };
    }


    protected override async Task ProcessExpressionAsync(IExpression expression, Settings settings, ICommandHost host, CancellationToken cancellationToken)
    {
        IExpression differentiated = expression
            .SimplifyAdvanced()
            .Differentiate(settings.ByVariable!)
            .SimplifyAdvanced();

        await host.Renderer.RenderLatexAsync(differentiated.ToLatex());
    }
}

