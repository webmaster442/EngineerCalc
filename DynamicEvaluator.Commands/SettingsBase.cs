namespace DynamicEvaluator.Commands;

public abstract class SettingsBase
{
    public abstract void Fill(IEnumerable<string> tokens);

    public virtual bool TryValidate(IList<string> errors)
    {
        return true;
    }
}
