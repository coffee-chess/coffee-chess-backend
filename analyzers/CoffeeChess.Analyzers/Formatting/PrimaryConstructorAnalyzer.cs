using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PrimaryConstructorAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error(
        "CC1004",
        "Wrap primary constructor parameters and keep the base list after the closing parenthesis");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.ParameterList);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var list = (ParameterListSyntax)context.Node;
        if (list.Parent is not TypeDeclarationSyntax type)
        {
            return;
        }
        var layout = new Layout(context, Rule);
        layout.CheckList(list, list.Parameters, primary: true);
        if (type.BaseList != null)
        {
            layout.Gap(type.BaseList.ColonToken, " ");
        }
    }
}
