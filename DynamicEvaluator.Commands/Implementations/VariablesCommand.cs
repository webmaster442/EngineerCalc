using System.Reflection.Metadata.Ecma335;

namespace DynamicEvaluator.Commands.Implementations;

internal sealed class VariablesCommand : VariablesCommandBase
{
    public VariablesCommand()
    {
        CommandInfo = new CommandInfo
        {
            Description = "Displays currently set variables",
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
        foreach (var variable in variables.Variables())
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
