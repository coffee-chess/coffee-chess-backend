using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AutoPropertyAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1010", "Keep auto-property accessors inline");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.AccessorList);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var list = (AccessorListSyntax)context.Node;
        if (list.Accessors.Any(a => a.Body != null || a.ExpressionBody != null))
        {
            return;
        }
        var layout = new Layout(context, Rule);
        layout.Gap(list.OpenBraceToken, " ");
        foreach (var item in list.Accessors)
        {
            layout.Gap(item.GetFirstToken(), " ");
        }
        layout.Gap(list.CloseBraceToken, " ");
    }
}
