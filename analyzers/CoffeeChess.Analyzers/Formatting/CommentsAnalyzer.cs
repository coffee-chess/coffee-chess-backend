using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CommentsAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1005", "Remove the comment");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSemanticModelAction(Check);
    }

    private static void Check(SemanticModelAnalysisContext context)
    {
        var root = context.SemanticModel.SyntaxTree.GetRoot(context.CancellationToken);
        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            if ((IsComment(trivia) && !IsSection(context, trivia)) || (trivia.IsKind(SyntaxKind.DisabledTextTrivia) &&
                SyntaxFactory
                    .ParseSyntaxTree(trivia.ToString())
                    .GetRoot()
                    .DescendantTrivia(descendIntoTrivia: true)
                    .Any(IsComment)))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, trivia.GetLocation()));
            }
        }
    }

    private static bool IsSection(SemanticModelAnalysisContext context, SyntaxTrivia trivia)
    {
        if (context.SemanticModel.Compilation.AssemblyName?.EndsWith(".UnitTests", System.StringComparison.Ordinal) != true ||
            trivia.Token.Parent?.FirstAncestorOrSelf<MethodDeclarationSyntax>() is not { Body: { } body } method ||
            !body.Span.Contains(trivia.Span) || TestSections.Parse(body) == null)
        {
            return false;
        }
        var symbol = context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken);
        return symbol != null && symbol
            .GetAttributes()
            .Any(a => a.AttributeClass?.ToDisplayString() == "TUnit.Core.TestAttribute") == true;
    }

    private static bool IsComment(SyntaxTrivia trivia)
    {
        return trivia.Kind() is
        SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia or
        SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia;
    }
}
