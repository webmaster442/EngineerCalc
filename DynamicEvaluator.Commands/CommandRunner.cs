using System.Reflection.Emit;

using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

public sealed class CommandRunner
{
    private readonly IServiceProvider _commandRegistrations;
    private readonly ICommandInfoProvider _commandInfoProvider;

    public CommandRunner(IServiceProvider commandRegistrations)
    {
        _commandRegistrations = commandRegistrations;
        _commandInfoProvider = commandRegistrations.GetRequiredService<ICommandInfoProvider>();
    }

    public IEnumerable<(string, CommandInfo)> GetCommandInfos()
        => _commandInfoProvider.GetCommandInfos(_commandRegistrations);

    public async Task<CommandResult> ExecuteAsync(string input, ICommandHost commandHost, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(input))
        {
            return new CommandResult.Success();
        }

        IReadOnlyList<string> tokens = Tokenize(input);

        if (tokens.Count == 0)
        {
            return new CommandResult.Success();
        }

        string commandName = tokens[0];
        ICommand? command = _commandRegistrations.GetKeyedService<ICommand>(commandName);

        return command == null
            ? new CommandResult.Error($"Command '{commandName}' not found.")
            : await command.ExecuteAsync(tokens.Skip(1), commandHost, cancellationToken);
    }

    internal static IReadOnlyList<string> Tokenize(string input)
    {
        List<string> tokens = new();
        System.Text.StringBuilder token = new();
        char quote = '\0';
        bool tokenStarted = false;

        foreach (char character in input)
        {
            if (quote != '\0')
            {
                token.Append(character);
                if (character == quote)
                {
                    quote = '\0';
                }

                continue;
            }

            if (character is '\'' or '"')
            {
                quote = character;
                token.Append(character);
                tokenStarted = true;
            }
            else if (char.IsWhiteSpace(character))
            {
                if (tokenStarted)
                {
                    tokens.Add(token.ToString());
                    token.Clear();
                    tokenStarted = false;
                }
            }
            else
            {
                token.Append(character);
                tokenStarted = true;
            }
        }

        if (tokenStarted)
        {
            tokens.Add(token.ToString());
        }

        return tokens;
    }
}
