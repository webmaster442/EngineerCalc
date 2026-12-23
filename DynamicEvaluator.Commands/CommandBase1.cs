namespace DynamicEvaluator.Commands;

public abstract class CommandBase<TSettings> : ICommand where TSettings: SettingsBase, new()
{
    public async Task<Result> ExecuteAsync(IEnumerable<string> inputTokens, IRenderer output, CancellationToken cancellationToken)
    {
        TSettings settings = new TSettings();
        settings.Fill(inputTokens);

        List<string> validationErrors = new();

        if (!settings.TryValidate(validationErrors))
        {
            string errorMessage = string.Join(Environment.NewLine, validationErrors);
            return new Result.Error(errorMessage);
        }

        return await ExecuteInternalAsync(settings, output, cancellationToken);
    }

    protected abstract Task<Result> ExecuteInternalAsync(TSettings settings, IRenderer output, CancellationToken cancellationToken);
}
