using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullCoalescingThrowAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1013", "Use an explicit null check before throwing");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.CoalesceExpression);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var right = ((BinaryExpressionSyntax)context.Node).Right;
        while (right is ParenthesizedExpressionSyntax nested)
        {
            right = nested.Expression;
        }
        if (right is ThrowExpressionSyntax)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, right.GetLocation()));
        }
    }
}
