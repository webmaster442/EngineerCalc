namespace DynamicEvaluator.Commands.Implementations;

internal sealed class ConstantsCommand : VariablesCommandBase
{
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
