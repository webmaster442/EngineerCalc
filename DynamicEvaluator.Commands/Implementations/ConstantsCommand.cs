namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ConstantsCommand : VariablesCommandBase
{
    public ConstantsCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Displays the available known constants",
            Arguments = new ArgumentInfo[]
            {
                new ArgumentInfo
                {
                    Name = "filter",
                    Description = "Optional filter to match variable names. Supports wildcard characters.",
                    IsOptional = true
                }
            }
        };
    }

    public override CommandInfo CommandInfo { get; }

    protected override bool FillTable(Table table, VariablesAndConstantsCollection variables, string filter)
    {
        bool wasFilled = false;
        foreach (var variable in variables.Constants())
        {
            if (string.IsNullOrEmpty(filter) || variable.Key.PatternMatch(filter))
            {
                table.Rows.Add(
                [
                    variable.Key,
                    variable.Value.ToString(),
                    variable.Value.TypeState.ToString()
                ]);
                wasFilled = true;
            }
        }
        return wasFilled;
    }
}
