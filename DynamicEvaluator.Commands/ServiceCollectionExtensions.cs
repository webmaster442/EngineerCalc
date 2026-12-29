using System.Diagnostics.CodeAnalysis;

using DynamicEvaluator.Commands.Implementations;

using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

public static class ServiceCollectionExtensions
{
    private static void AddCommand<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TCommand>(
        IServiceCollection services, CommandInfoProvider infoProvider, string name)
        where TCommand: class, ICommand
    {
        services.AddKeyedSingleton<ICommand, TCommand>(name);
        infoProvider.AddCommand(name);
    }

    public static void RegisterCommands(this IServiceCollection services)
    {
        var infoProvider = new CommandInfoProvider();
        services.AddSingleton<ICommandInfoProvider>(infoProvider);

        AddCommand<ClearCommand>(services, infoProvider, ".clear");
        AddCommand<ConstantsCommand>(services, infoProvider, ".constants");
        AddCommand<DifferentiateCommand>(services, infoProvider, ".differentiate");
        AddCommand<InfixCommand>(services, infoProvider, ".infix");
        AddCommand<PostfixCommand>(services, infoProvider, ".postfix");
        AddCommand<SimplifyCommand>(services, infoProvider, ".simplify");
        AddCommand<UnsetCommand>(services, infoProvider, ".unset");
        AddCommand<VariablesCommand>(services, infoProvider, ".variables");
        AddCommand<VersionCommand>(services, infoProvider, ".version");
        AddCommand<ClearHistoryCommand>(services, infoProvider, ".clearhistory");
    }
}
