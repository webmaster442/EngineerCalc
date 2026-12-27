using DynamicEvaluator.TypeSystem;

namespace DynamicEvaluator;

public sealed class ExpressionAutocomplete
{
    private readonly HashSet<string> _functionNames;

    public ExpressionAutocomplete()
    {
        var functionFactory = new FunctionFactory(new DummyTimePointProvider());
        _functionNames = functionFactory.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<string> GetSuggestions(string input,
                                              int cursorPosition,
                                              bool isRpn,
                                              IReadOnlySet<string> variablesAndConstants)
    {
        return isRpn
            ? GetRpnSuggestions(input, cursorPosition, variablesAndConstants)
            : GetInfixSuggestions(input, cursorPosition, variablesAndConstants);
    }

    private IEnumerable<string> GetInfixSuggestions(string input, int cursorPosition, IReadOnlySet<string> setVariablesAndConstants)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(setVariablesAndConstants);
        ArgumentOutOfRangeException.ThrowIfNegative(cursorPosition);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(cursorPosition, input.Length);

        int prefixStart = cursorPosition;
        while (prefixStart > 0 && IsIdentifierCharacter(input[prefixStart - 1]))
        {
            --prefixStart;
        }

        string prefix = input[prefixStart..cursorPosition];
        var candidates = new HashSet<string>(_functionNames, StringComparer.OrdinalIgnoreCase);
        candidates.UnionWith(setVariablesAndConstants);

        return candidates
            .Where(candidate => candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(candidate => candidate, StringComparer.OrdinalIgnoreCase)
            .ThenBy(candidate => candidate, StringComparer.Ordinal);
    }

    private IEnumerable<string> GetRpnSuggestions(string input, int cursorPosition, IReadOnlySet<string> setVariablesAndConstants)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(setVariablesAndConstants);
        ArgumentOutOfRangeException.ThrowIfNegative(cursorPosition);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(cursorPosition, input.Length);

        bool inSingleQuote = false;
        bool inDoubleQuote = false;
        for (int index = 0; index < cursorPosition; ++index)
        {
            if (input[index] == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
            }
            else if (input[index] == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
            }
        }

        if (inSingleQuote || inDoubleQuote)
        {
            return Enumerable.Empty<string>();
        }

        int tokenStart = cursorPosition;
        while (tokenStart > 0 && !char.IsWhiteSpace(input[tokenStart - 1]))
        {
            --tokenStart;
        }

        string prefix = input[tokenStart..cursorPosition];
        if (prefix.Any(character => !IsIdentifierCharacter(character)))
        {
            return Enumerable.Empty<string>();
        }

        var candidates = new HashSet<string>(_functionNames, StringComparer.OrdinalIgnoreCase);
        candidates.UnionWith(setVariablesAndConstants);

        return candidates
            .Where(candidate => candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(candidate => candidate, StringComparer.OrdinalIgnoreCase)
            .ThenBy(candidate => candidate, StringComparer.Ordinal);
    }

    private static bool IsIdentifierCharacter(char character)
        => character == '_'
            || ('a' <= character && character <= 'z')
            || ('A' <= character && character <= 'Z');
}
