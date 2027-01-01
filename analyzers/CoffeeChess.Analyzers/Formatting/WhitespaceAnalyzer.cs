using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class WhitespaceAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1011", "Use spaces and LF line endings");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxTreeAction(Check);
    }

    private static void Check(SyntaxTreeAnalysisContext context)
    {
        foreach (var trivia in context.Tree
            .GetRoot(context.CancellationToken)
            .DescendantTrivia())
        {
            if ((trivia.IsKind(SyntaxKind.EndOfLineTrivia) && trivia.ToString() != "\n") ||
                (trivia.IsKind(SyntaxKind.WhitespaceTrivia) && trivia
                    .ToString()
                    .Contains('\t')))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, trivia.GetLocation()));
            }
        }
    }
}
