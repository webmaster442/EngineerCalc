namespace DynamicEvaluator.Commands;

public interface IArgumentParser
{
    bool GetSwitch(string name, bool fallbackValue = false);
    IParsable<T> GetOption<T>(string name, T fallbackValue) where T: IParsable<T>;
    string GetOption(string name, string fallbackValue);
    string? GetArgument(int index);
}
