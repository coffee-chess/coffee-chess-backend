using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConstraintIndentationAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1009", "Indent constraints by four spaces on separate lines");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.TypeParameterConstraintClause);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var clause = (TypeParameterConstraintClauseSyntax)context.Node;
        var layout = new Layout(context, Rule);
        layout.Gap(clause.WhereKeyword, layout.Continuation(clause.Parent!.SpanStart));
    }
}
