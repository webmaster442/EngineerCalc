namespace DynamicEvaluator.Commands.Implementations;

internal abstract class VariablesCommandBase : CommandBase<VariablesCommandBase.Settings>
{
    internal sealed class Settings : SettingsBase
    {
        public string Filter { get; set; } = string.Empty;
    
        public override void Parse(IArgumentParser argumentParser)
        {
            Filter = argumentParser.GetOption("--name", string.Empty);
        }
    }

    protected override async Task<CommandResult> ExecuteInternalAsync(Settings settings, ICommandHost host, CancellationToken cancellationToken)
    {
        Table table = new Table
        {
            Headers = ["Name", "Value", "Type"]
        };

        bool wasFilled = FillTable(table, host.Session.Variables, settings.Filter);
        if (!wasFilled)
        {
            return new CommandResult.Error("No variables found matching the filter.");
        }
        else
        {
            await host.Renderer.WriteTableAsync(table);
            return CommandResult.SuccessResult;
        }
    }

    protected abstract bool FillTable(Table table, VariablesAndConstantsCollection variables, string filter);
}
