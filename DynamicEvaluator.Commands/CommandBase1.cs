namespace DynamicEvaluator.Commands;

public closed class CommandBase<TSettings> : ICommand where TSettings : SettingsBase, new()
{
    protected sealed class ArgumentParser : IArgumentParser
    {
        private readonly Dictionary<string, string> _options;
        private readonly HashSet<string> _switches;
        private readonly List<string> _arguments;

        public ArgumentParser(IEnumerable<string> inputTokens)
        {
            ArgumentNullException.ThrowIfNull(inputTokens);
            _options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            _switches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _arguments = new List<string>();

            string? name = null;
            foreach (string token in inputTokens)
            {
                ArgumentNullException.ThrowIfNull(token);
                bool isName = token.Length > 1 && token[0] == '-'
                    && !double.TryParse(token, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _)
                    && !double.TryParse(token, out _);

                if (isName)
                {
                    name = token;
                    _options.Remove(name);
                    _switches.Add(name);
                }
                else if (name != null)
                {
                    _switches.Remove(name);
                    _options[name] = token;
                    name = null;
                }
                else
                {
                    _arguments.Add(token);
                }
            }
        }

        public string? GetArgument(int index)
        {
            return index >= 0 && index < _arguments.Count
                ? _arguments[index]
                : null;
        }

        public IParsable<T> GetOption<T>(string name, T fallbackValue) where T : IParsable<T>
        {
            if (_options.TryGetValue(name, out string? value))
            {
                return T.TryParse(value, null, out T? result)
                    ? result 
                    : fallbackValue;
            }
            return fallbackValue;
        }

        public string GetOption(string name, string fallbackValue)
        {
            return _options.TryGetValue(name, out var value)
                ? value 
                : fallbackValue;
        }

        public bool GetSwitch(string name, bool fallbackValue = false)
        {
            return _switches.Contains(name) || fallbackValue;
        }
    }

    public abstract CommandInfo CommandInfo { get; }

    public async Task<CommandResult> ExecuteAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        TSettings settings = new TSettings();
        settings.Parse(new ArgumentParser(inputTokens));

        List<string> validationErrors = new();

        if (!settings.TryValidate(validationErrors))
        {
            string errorMessage = string.Join(Environment.NewLine, validationErrors);
            return new CommandResult.Error(errorMessage);
        }

        return await ExecuteInternalAsync(settings, host, cancellationToken);
    }

    protected abstract Task<CommandResult> ExecuteInternalAsync(TSettings settings, ICommandHost host, CancellationToken cancellationToken);
}
