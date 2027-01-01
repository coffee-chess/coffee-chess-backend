using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MethodChainingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1003", "Place each chained call on a separate line");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.InvocationExpression);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var call = (InvocationExpressionSyntax)context.Node;
        if (call.Expression is not MemberAccessExpressionSyntax access)
        {
            return;
        }
        var layout = new Layout(context, Rule);
        if (call.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax })
        {
            return;
        }
        var chained = access.Expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax };
        var separator = chained ? layout.Continuation(call.SpanStart) : "";
        while (true)
        {
            layout.Gap(access.OperatorToken, separator);
            if (access.Expression is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax previous })
            {
                break;
            }
            access = previous;
        }
    }
}
