namespace DynamicEvaluator.Commands;

internal interface ICommandInfoProvider
{
    IEnumerable<(string, CommandInfo)> GetCommandInfos(IServiceProvider services);
}
