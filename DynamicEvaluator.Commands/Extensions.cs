using DynamicEvaluator.Commands.Implementations;

using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

public static class Extensions
{
    public static void RegisterCommands(this IServiceCollection services)
    {
        services.AddKeyedSingleton<ICommand, ClearCommand>(".clear");
        services.AddKeyedSingleton<ICommand, ConstantsCommand>(".constants");
        services.AddKeyedSingleton<ICommand, InfixCommand>(".infix");
        services.AddKeyedSingleton<ICommand, PostfixCommand>(".postfix");
        services.AddKeyedSingleton<ICommand, VariablesCommand>(".variables");
        services.AddKeyedSingleton<ICommand, VersionCommand>(".version");
    }
}
