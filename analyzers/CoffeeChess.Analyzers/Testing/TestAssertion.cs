using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CoffeeChess.Analyzers;

internal sealed class TestAssertion(
    ExpressionSyntax actual,
    bool throwsException,
    bool hasExpectedLocal)
{
    internal ExpressionSyntax Actual { get; } = actual;

    internal bool ThrowsException { get; } = throwsException;

    internal bool HasExpectedLocal { get; } = hasExpectedLocal;

    internal static TestAssertion? Parse(UnitTest test, TestSections sections)
    {
        var assertion = sections.Assertion;
        if (assertion == null)
        {
            return null;
        }
        var calls = test.Method
            .DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(call => IsAssert(test, call))
            .ToArray();
        if (calls.Length != 1 || calls[0].ArgumentList.Arguments.Count == 0)
        {
            return null;
        }
        var chain = Members(assertion)
            .ToArray();
        if (chain.Length < 2 || chain.Any(m => m.Name.Identifier.ValueText is "And" or "Or"))
        {
            return null;
        }
        var root = chain.FirstOrDefault(m => m.Parent == calls[0]);
        if (root == null || root.Name.Identifier.ValueText != "That" || root.Parent == assertion)
        {
            return null;
        }
        var hasExpectedLocal = chain.Any(member => UsesExpectedLocal(test, member));
        var throws = chain.Any(m => m.Name.Identifier.ValueText is "Throws" or "ThrowsExactly" or "ThrowsException");
        return new TestAssertion(calls[0].ArgumentList.Arguments[0].Expression, throws, hasExpectedLocal);
    }

    private static bool UsesExpectedLocal(UnitTest test, MemberAccessExpressionSyntax member)
    {
        if (member.Name.Identifier.ValueText is not ("IsEqualTo" or "IsNotEqualTo") ||
            member.Parent is not InvocationExpressionSyntax comparison ||
            comparison.ArgumentList.Arguments.FirstOrDefault()?.Expression is not IdentifierNameSyntax expected)
        {
            return false;
        }
        var symbol = test.Context.SemanticModel.GetSymbolInfo(expected, test.Context.CancellationToken).Symbol;
        return symbol is ILocalSymbol { IsConst: false } local &&
            local.DeclaringSyntaxReferences.Any(
                r => r.GetSyntax(test.Context.CancellationToken) is
                    VariableDeclaratorSyntax { Initializer.Value: BaseObjectCreationExpressionSyntax });
    }

    private static bool IsAssert(UnitTest test, InvocationExpressionSyntax call)
    {
        var symbol = test.Context.SemanticModel.GetSymbolInfo(call, test.Context.CancellationToken).Symbol;
        return symbol?.ContainingType?.ToDisplayString() == "TUnit.Assertions.Assert";
    }

    private static IEnumerable<MemberAccessExpressionSyntax> Members(ExpressionSyntax expression)
    {
        while (expression is InvocationExpressionSyntax or MemberAccessExpressionSyntax)
        {
            if (expression is InvocationExpressionSyntax call)
            {
                expression = call.Expression;
            }
            else if (expression is MemberAccessExpressionSyntax member)
            {
                yield return member;
                expression = member.Expression;
            }
        }
    }
}
