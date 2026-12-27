namespace DynamicEvaluator.Commands.Implementations;

internal sealed class VariablesCommand : VariablesCommandBase
{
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
