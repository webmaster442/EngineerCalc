namespace DynamicEvaluator.Commands;

public abstract class CommandBase<TSettings> where TSettings: SettingsBase, new()
{
    public async Task<Result> ExecuteAsync(string input, IRenderer output, CancellationToken cancellationToken)
    {
        IEnumerable<string> tokens = Tokenize(input);
        
        TSettings settings = new TSettings();
        settings.Fill(tokens);

        List<string> validationErrors = new();

        if (!settings.TryValidate(validationErrors))
        {
            string errorMessage = string.Join(Environment.NewLine, validationErrors);
            return new Error(errorMessage);
        }

        return await ExecuteInternalAsync(settings, output, cancellationToken);
    }

    protected abstract Task<Result> ExecuteInternalAsync(TSettings settings, IRenderer output, CancellationToken cancellationToken);

    private IEnumerable<string> Tokenize(string input)
    {

    }
}
