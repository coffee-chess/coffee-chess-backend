using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InfrastructureDependencyAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3008", "Do not use infrastructure types in the domain");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterCompilationStartAction(
            start =>
            {
                if (start.Compilation.AssemblyName == "CoffeeChess.Domain")
                {
                    start.RegisterSyntaxNodeAction(CheckReference, SyntaxKind.IdentifierName, SyntaxKind.GenericName);
                }
            });
    }

    private static void CheckReference(SyntaxNodeAnalysisContext context)
    {
        var symbol = context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol;
        var type = symbol as INamedTypeSymbol ?? symbol?.ContainingType;
        if (type?.ContainingAssembly?.Name == "CoffeeChess.Infrastructure" ||
            (type?.ContainingNamespace?.ToDisplayString() + ".").StartsWith("CoffeeChess.Infrastructure.", StringComparison.Ordinal))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Node.GetLocation()));
        }
    }
}
