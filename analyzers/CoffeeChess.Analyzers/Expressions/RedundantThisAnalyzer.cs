using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RedundantThisAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1006", "Remove redundant this qualification");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(CheckThis, SyntaxKind.SimpleMemberAccessExpression);
    }

    private static void CheckThis(SyntaxNodeAnalysisContext context)
    {
        var access = (MemberAccessExpressionSyntax)context.Node;
        if (access.Expression is not ThisExpressionSyntax)
        {
            return;
        }
        var model = context.SemanticModel;
        if (model
            .LookupSymbols(access.SpanStart, name: access.Name.Identifier.ValueText)
            .Any(symbol => symbol is IParameterSymbol or ILocalSymbol or IRangeVariableSymbol))
        {
            return;
        }
        var target = access.Parent is InvocationExpressionSyntax call && call.Expression == access
            ? (ExpressionSyntax)call : access;
        var original = model.GetSymbolInfo(target, context.CancellationToken).Symbol;
        var replacement = target is InvocationExpressionSyntax invocation
            ? (ExpressionSyntax)invocation.WithExpression(access.Name) : access.Name;
        var resolved = model.GetSpeculativeSymbolInfo(access.SpanStart, replacement, SpeculativeBindingOption.BindAsExpression).Symbol;
        if (original != null && SymbolEqualityComparer.Default.Equals(original, resolved))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, access.Expression.GetLocation()));
        }
    }
}
