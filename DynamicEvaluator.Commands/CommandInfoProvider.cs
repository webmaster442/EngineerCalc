using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

internal sealed record class CommandInfoProvider : ICommandInfoProvider
{
    private readonly HashSet<string> _commandNames;

    public CommandInfoProvider()
    {
        _commandNames = new HashSet<string>();
    }

    public IEnumerable<(string, CommandInfo)> GetCommandInfos(IServiceProvider services)
    {
        foreach (var name in _commandNames)
        {
            ICommand cmd = services.GetRequiredKeyedService<ICommand>(name);
            yield return (name, cmd.CommandInfo);
        }
    }

    internal void AddCommand(string name)
        => _commandNames.Add(name);
}
