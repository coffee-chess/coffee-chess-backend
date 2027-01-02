using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

public abstract class TestAnalyzer(
    DiagnosticDescriptor rule) : TestProjectAnalyzer(rule)
{
    private protected sealed override void RegisterChecks(CompilationStartAnalysisContext start)
    {
        var check = CreateCheck();
        start.RegisterSyntaxNodeAction(
            node =>
            {
                var test = UnitTest.TryCreate(node);
                if (test != null)
                {
                    check(test);
                }
            },
            SyntaxKind.ClassDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordStructDeclaration);
    }

    private protected abstract Action<UnitTest> CreateCheck();

    private protected void Report(UnitTest test, Location? location = null)
    {
        test.Context.ReportDiagnostic(Diagnostic.Create(Rule, location ?? test.Type.Identifier.GetLocation()));
    }
}
