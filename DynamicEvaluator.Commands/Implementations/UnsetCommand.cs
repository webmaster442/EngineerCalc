namespace DynamicEvaluator.Commands.Implementations;

internal sealed class UnsetCommand : CommandBase<UnsetCommand.Arguments>
{
    internal sealed class Arguments : SettingsBase
    {
        public bool All { get; set; } = false;

        public string? VariableName { get; set; } = string.Empty;

        public override void Parse(IArgumentParser argumentParser)
        {
            All = argumentParser.GetSwitch("--all", false);
            VariableName = argumentParser.GetArgument(0);
        }

        public override bool TryValidate(IList<string> errors)
        {
            if (All && !string.IsNullOrWhiteSpace(VariableName))
                errors.Add("Cannot specify both --all and a name");

            if (string.IsNullOrWhiteSpace(VariableName) && !All)
                errors.Add("Variable name cannot be empty");

            return errors.Count == 0;
        }
    }

    public UnsetCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Unsets a variable or all variables.",
            Arguments = new ArgumentInfo[]
            {
                new ArgumentInfo
                {
                    Name = "--all",
                    Description = "Unset all variables",
                    IsOptional = true
                },
                new ArgumentInfo
                {
                    Name = "<variable_name>",
                    Description = "The name of the variable to unset. Optional if --all is specified.",
                    IsOptional = true
                }
            }
        };
    }

    public override CommandInfo CommandInfo { get; }


    protected override async Task<CommandResult> ExecuteInternalAsync(Arguments settings, ICommandHost host, CancellationToken cancellationToken)
    {
        if (settings.All)
        {
            host.Session.Variables.Clear();
            return CommandResult.SuccessResult;
        }

        if (host.Session.Variables.IsConstant(settings.VariableName!))
        {
            return new CommandResult.Error($"Cannot unset constant '{settings.VariableName}'.");
        }

        if (!host.Session.Variables.IsVariable(settings.VariableName!))
        {
            return new CommandResult.Error($"Variable '{settings.VariableName}' does not exist.");
        }

        host.Session.Variables.Remove(settings.VariableName!);
        return CommandResult.SuccessResult;
    }
}
