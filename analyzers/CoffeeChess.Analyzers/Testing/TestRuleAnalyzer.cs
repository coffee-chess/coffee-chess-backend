using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

public abstract class TestRuleAnalyzer(
    DiagnosticDescriptor rule) : RuleAnalyzer
{
    public sealed override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(rule);

    protected sealed override void Register(AnalysisContext context)
    {
        context.RegisterCompilationStartAction(
            start =>
            {
                if (start.Compilation.AssemblyName?.EndsWith(".UnitTests", StringComparison.Ordinal) == true)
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
            });
    }

    private protected abstract Action<UnitTest> CreateCheck();

    private protected void Report(UnitTest test, Location? location = null)
    {
        test.Context.ReportDiagnostic(Diagnostic.Create(rule, location ?? test.Type.Identifier.GetLocation()));
    }
}
