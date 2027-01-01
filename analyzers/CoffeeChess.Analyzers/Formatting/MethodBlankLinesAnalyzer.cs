using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MethodBlankLinesAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1012", "Remove blank lines inside method bodies");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.Block);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var block = (BlockSyntax)context.Node;
        if (block.Parent is not (BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax))
        {
            return;
        }
        if (block
            .Ancestors()
            .OfType<BlockSyntax>()
            .Any(b => b.Parent is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax))
        {
            return;
        }
        var text = block.SyntaxTree.GetText(context.CancellationToken);
        foreach (var trivia in block.DescendantTrivia())
        {
            if (!trivia.IsKind(SyntaxKind.EndOfLineTrivia) || !block.Span.Contains(trivia.Span))
            {
                continue;
            }
            var line = text.Lines.GetLineFromPosition(trivia.SpanStart);
            if (string.IsNullOrWhiteSpace(line.ToString()))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, trivia.GetLocation()));
            }
        }
    }
}
