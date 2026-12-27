using DynamicEvaluator.Commands.Implementations;

using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

public static class ServiceCollectionExtensions
{
    public static void RegisterCommands(this IServiceCollection services)
    {
        services.AddKeyedSingleton<ICommand, ClearCommand>(".clear");
        services.AddKeyedSingleton<ICommand, ConstantsCommand>(".constants");
        services.AddKeyedSingleton<ICommand, DifferentiateCommand>(".differentiate");
        services.AddKeyedSingleton<ICommand, InfixCommand>(".infix");
        services.AddKeyedSingleton<ICommand, PostfixCommand>(".postfix");
        services.AddKeyedSingleton<ICommand, SimplifyCommand>(".simplify");
        services.AddKeyedSingleton<ICommand, UnsetCommand>(".unset");
        services.AddKeyedSingleton<ICommand, VariablesCommand>(".variables");
        services.AddKeyedSingleton<ICommand, VersionCommand>(".version");
    }
}
