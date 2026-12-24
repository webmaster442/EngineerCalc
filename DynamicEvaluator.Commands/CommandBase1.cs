namespace DynamicEvaluator.Commands;

public closed class CommandBase<TSettings> : ICommand where TSettings: SettingsBase, new()
{
    public async Task<CommandResult> ExecuteAsync(IEnumerable<string> inputTokens, ICommandHost host, CancellationToken cancellationToken)
    {
        TSettings settings = new TSettings();
        settings.Fill(inputTokens);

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
