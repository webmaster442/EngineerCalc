namespace DynamicEvaluator.Commands;

public abstract class SettingsBase
{
    public SettingsBase() { }

    public abstract void Parse(IArgumentParser argumentParser);

    public virtual bool TryValidate(IList<string> errors)
    {
        return true;
    }
}
