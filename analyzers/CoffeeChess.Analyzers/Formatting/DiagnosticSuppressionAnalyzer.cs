using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DiagnosticSuppressionAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        "CC1016",
        "Do not suppress diagnostics",
        "Remove the diagnostic suppression",
        "CoffeeChess",
        DiagnosticSeverity.Error,
        true,
        customTags: new[] { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler });

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxTreeAction(CheckDirectives);
        context.RegisterSyntaxNodeAction(CheckAttribute, SyntaxKind.Attribute);
    }

    private static void CheckDirectives(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        foreach (var trivia in root.DescendantTrivia())
        {
            if (trivia.IsKind(SyntaxKind.PragmaWarningDirectiveTrivia) &&
                trivia.GetStructure() is PragmaWarningDirectiveTriviaSyntax directive &&
                directive.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, directive.GetLocation()));
            }
        }
    }

    private static void CheckAttribute(SyntaxNodeAnalysisContext context)
    {
        var attribute = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken).Type;
        if (attribute?.ToDisplayString() is "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute" or
            "System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute")
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Node.GetLocation()));
        }
    }
}
