//-----------------------------------------------------------------------------
// (c) 2024-2026 Ruzsinszki Gábor
// This code is licensed under MIT license (see LICENSE for details)
//-----------------------------------------------------------------------------

using System.Diagnostics.CodeAnalysis;

using DynamicEvaluator.Expressions;
using DynamicEvaluator.Expressions.Specific;
using DynamicEvaluator.Logic;
using DynamicEvaluator.TypeSystem;

namespace DynamicEvaluator;

public static class IExpressionExtensions
{
    public static bool IsCacheable(this IExpression expression, VariablesAndConstantsCollection varaiblesConstants)
    {
        var flatted = expression.Flatten();
        var variables = flatted.OfType<VariableExpression>();

        foreach (var variable in variables)
        {
            if (!varaiblesConstants.IsConstant(variable.Identifier))
            {
                return false;
            }
        }

        return true;
    }

    private static IEnumerable<IExpression> Flatten(this IExpression expression)
    {
        Stack<IExpression> expressions = new Stack<IExpression>();

        expressions.Push(expression);

        while (expressions.Count > 0)
        {
            var n = expressions.Pop();

            if (n is RewritableExpression rewritable)
            {
                if (rewritable.Rewritten != null)
                    expressions.Push(rewritable.Rewritten);
                continue;
            }

            if (n != null)
            {
                yield return n;
            }

            if (n is BinaryExpression bin)
            {
                if (bin.Left != null)
                    expressions.Push(bin.Left);
                if (bin.Right != null)
                    expressions.Push(bin.Right);
            }
            else if (n is UnaryExpression un)
            {
                if (un.Child != null)
                    expressions.Push(un.Child);
            }
        }
    }

    public static List<int> GetMinterms(this IExpression expression, out string[] variableNames)
    {
        var flatExpression = expression.Flatten();

        variableNames = flatExpression
            .OfType<VariableExpression>()
            .Select(v => v.Identifier)
            .Distinct()
            .ToArray();


        if (variableNames.Length > 24)
            throw new InvalidOperationException("Too many variables");

        int combinations = 1 << variableNames.Length;
        List<int> result = new List<int>();
        VariablesAndConstantsCollection variables = new();

        for (int i = 0; i < combinations; i++)
        {
            string pattern = Utilities.GetBinaryValue(i, variableNames.Length);
            for (int j = 0; j < variableNames.Length; j++)
            {
                variables[variableNames[j]] = pattern[j] == '1' ? Result.FromBoolean(true) : Result.FromBoolean(false);
            }

            Result evaluated = expression.Evaluate(variables);

            if (evaluated.TypeState == TypeState.Boolean && evaluated.CastToBoolean())
            {
                result.Add(i);
            }
        }
        return result;

    }

    private static bool IsLogicExpressionNode(IExpression expression)
    {
        return expression is AndExpression
            || expression is OrExpression
            || expression is LogicNegateExpression
            || (expression is ConstantExpression constant && constant.Value.TypeState == TypeState.Boolean)
            || expression is VariableExpression;
    }

    public static bool IsLogicExpression(this IExpression expression)
    {
        var flat = expression.Flatten();
        return flat.All(IsLogicExpressionNode);
    }

    public static bool TryGetConstantValue(this IExpression expression, out dynamic value)
    {
        if (expression is ConstantExpression constant)
        {
            value = constant.Value;
            return true;
        }
        value = 0;
        return false;
    }

    public static bool TrySimplfyAsLogicExpression(this IExpression expression, [NotNullWhen(true)] out IExpression? simplified)
    {
        if (!IsLogicExpression(expression))
        {
            simplified = expression;
            return false;
        }

        try
        {
            var minterms = GetMinterms(expression, out string[] names);
            var expressionString = QuineMcclusky.GetSimplified(minterms, Enumerable.Empty<int>(), names.Length, new QuineMcCluskeyConfig
            {
                VariableNamesToUse = names,
            });

            ExpressionFactory factory = new ExpressionFactory(new DummyTimePointProvider());
            simplified = factory.Create(expressionString);
            return true;
        }
        catch (Exception)
        {
            simplified = null;
            return false;
        }
    }

    public static IExpression SimplifyAdvanced(this IExpression expression)
    {
        if (expression.TrySimplfyAsLogicExpression(out IExpression? simplified))
        {
            return simplified;
        }
        IExpression iterated = expression;
        for (int i=0; i<3; i++)
        {
            iterated = iterated.Simplify();
        }
        return iterated;
    }

}
