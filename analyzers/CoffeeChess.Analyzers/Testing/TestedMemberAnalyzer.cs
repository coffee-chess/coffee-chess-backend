using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestedMemberAnalyzer() : TestRuleAnalyzer(Error(
    "CC2011",
    "Exercise the named member once in one When statement, or inside Assert.That with an empty When for exceptions"))
{
    private protected override void Check(UnitTest test)
    {
        if (test.Sections is not { } sections || TestAssertion.Parse(test, sections) is not { } assertion)
        {
            return;
        }
        SyntaxNode? action = null;
        if (assertion.ThrowsException)
        {
            if (sections.When.Length == 0 && assertion.Actual is AnonymousFunctionExpressionSyntax lambda)
            {
                action = lambda.Body;
            }
        }
        else if (sections.When.Length == 1)
        {
            action = sections.When[0];
        }
        var references = test.Method.Body!
            .DescendantNodes()
            .Where(node => Matches(test, node))
            .ToArray();
        if (action == null || references.Length != 1 || !action.Span.Contains(references[0].Span) ||
            references[0] != action && references[0]
                .Ancestors()
                .TakeWhile(parent => parent != action)
                .Any(parent => parent is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax))
        {
            Report(test);
        }
    }

    private static bool Matches(UnitTest test, SyntaxNode node)
    {
        if (node is not (InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or IdentifierNameSyntax or BinaryExpressionSyntax
            or PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax or ElementAccessExpressionSyntax))
        {
            return false;
        }
        var symbol = test.Context.SemanticModel.GetSymbolInfo(node, test.Context.CancellationToken).Symbol;
        if (symbol?.ContainingType?.Name != test.Target)
        {
            return false;
        }
        var name = symbol switch
        {
            IPropertySymbol property => property.Name,
            IMethodSymbol { MethodKind: MethodKind.Constructor } => "Constructor",
            IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator or MethodKind.BuiltinOperator } op =>
                op.Name.Substring(3) + "Operator",
            IMethodSymbol method when node is InvocationExpressionSyntax => method.Name,
            _ => null,
        };
        return name == test.Member;
    }
}
