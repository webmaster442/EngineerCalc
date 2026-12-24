using DynamicEvaluator;

namespace DynamicEvaluator.Commands;

public sealed record class SessionData
{
    public VariablesAndConstantsCollection Variables { get; }

    public ParseMode ParseMode { get; set; }

    public SessionData()
    {
        Variables = new();
        ParseMode = ParseMode.Infix;
    }
}
