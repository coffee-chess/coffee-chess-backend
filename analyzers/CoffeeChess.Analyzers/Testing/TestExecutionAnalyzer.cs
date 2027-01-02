using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestExecutionAnalyzer() : TestProjectAnalyzer(Error(
    "CC2004",
    "Remove test skipping, explicit execution or parallelism restrictions"))
{
    private protected override void RegisterChecks(CompilationStartAnalysisContext start)
    {
        start.RegisterSyntaxNodeAction(CheckAttribute, SyntaxKind.Attribute);
        start.RegisterSymbolAction(CheckBaseType, SymbolKind.NamedType);
        start.RegisterOperationAction(CheckCall, OperationKind.Invocation);
    }

    private static bool IsSkipAttribute(INamedTypeSymbol? type)
    {
        while (type != null)
        {
            if (type.ToDisplayString() == "TUnit.Core.SkipAttribute")
            {
                return true;
            }
            type = type.BaseType;
        }
        return false;
    }

    private void CheckAttribute(SyntaxNodeAnalysisContext context)
    {
        var type = context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol?.ContainingType;
        if (IsSkipAttribute(type) || type?.ToDisplayString() is "TUnit.Core.ExplicitAttribute" or "TUnit.Core.NotInParallelAttribute")
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Node.GetLocation()));
        }
    }

    private void CheckBaseType(SymbolAnalysisContext context)
    {
        if (IsSkipAttribute(((INamedTypeSymbol)context.Symbol).BaseType))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Symbol.Locations[0]));
        }
    }

    private void CheckCall(OperationAnalysisContext context)
    {
        var method = ((IInvocationOperation)context.Operation).TargetMethod;
        if (method.Name is "Test" or "When" or "Unless" && method.ContainingType.ToDisplayString() == "TUnit.Core.Skip")
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation()));
        }
    }
}
