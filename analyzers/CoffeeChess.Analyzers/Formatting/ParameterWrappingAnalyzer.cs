using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ParameterWrappingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1002", "Wrap parameters according to max_line_length");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.ParameterList);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var list = (ParameterListSyntax)context.Node;
        if (list.Parent is BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax)
        {
            new Layout(context, Rule).CheckList(list, list.Parameters);
        }
    }
}
