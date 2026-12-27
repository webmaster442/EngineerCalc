namespace DynamicEvaluator.Commands.Implementations;

internal sealed class UnsetCommand : CommandBase<UnsetCommand.Arguments>
{
    internal sealed class Arguments : SettingsBase
    {
        public bool All { get; set; } = false;

        public string VariableName { get; set; } = string.Empty;

        public override void Parse(IArgumentParser argumentParser)
        {
            All = argumentParser.GetSwitch("--all", false);
            VariableName = argumentParser.GetOption("--name", string.Empty);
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

    protected override async Task<CommandResult> ExecuteInternalAsync(Arguments settings, ICommandHost host, CancellationToken cancellationToken)
    {
        if (settings.All)
        {
            host.Session.Variables.Clear();
            return CommandResult.SuccessResult;
        }

        if (host.Session.Variables.IsConstant(settings.VariableName))
        {
            return new CommandResult.Error($"Cannot unset constant '{settings.VariableName}'.");
        }

        if (!host.Session.Variables.IsVariable(settings.VariableName))
        {
            return new CommandResult.Error($"Variable '{settings.VariableName}' does not exist.");
        }

        host.Session.Variables.Remove(settings.VariableName);
        return CommandResult.SuccessResult;
    }
}
