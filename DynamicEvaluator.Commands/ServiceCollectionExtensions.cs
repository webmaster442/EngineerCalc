using DynamicEvaluator.Commands.Implementations;

using Microsoft.Extensions.DependencyInjection;

namespace DynamicEvaluator.Commands;

public static class ServiceCollectionExtensions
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

internal static class StringExtensions
{
    public static bool PatternMatch(this string input,
                                    string pattern,
                                    bool ignoreCase = true)
    {
        if (input == null || pattern == null)
            return false;

        var comparison = ignoreCase
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        int inputIndex = 0;
        int patternIndex = 0;

        int starIndex = -1;
        int retryIndex = -1;

        while (inputIndex < input.Length)
        {
            // Exact match or single-character wildcard
            if (patternIndex < pattern.Length &&
                (pattern[patternIndex] == '?' || string.Compare(input, inputIndex, pattern, patternIndex, 1, comparison) == 0))
            {
                inputIndex++;
                patternIndex++;
            }
            // Multiple-character wildcard
            else if (patternIndex < pattern.Length &&
                     pattern[patternIndex] == '*')
            {
                starIndex = patternIndex++;
                retryIndex = inputIndex;
            }
            // Backtrack and let '*' consume another character
            else if (starIndex != -1)
            {
                patternIndex = starIndex + 1;
                inputIndex = ++retryIndex;
            }
            else
            {
                return false;
            }
        }

        // Skip trailing '*' characters
        while (patternIndex < pattern.Length &&
               pattern[patternIndex] == '*')
        {
            patternIndex++;
        }

        return patternIndex == pattern.Length;
    }
}
