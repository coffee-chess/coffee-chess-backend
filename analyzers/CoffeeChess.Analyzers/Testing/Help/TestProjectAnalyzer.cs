using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

public abstract class TestProjectAnalyzer(
    DiagnosticDescriptor rule) : RuleAnalyzer
{
    public sealed override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    private protected DiagnosticDescriptor Rule { get; } = rule;

    protected sealed override void Register(AnalysisContext context)
    {
        context.RegisterCompilationStartAction(
            start =>
            {
                if (start.Compilation.AssemblyName?.EndsWith(".UnitTests", StringComparison.Ordinal) == true)
                {
                    RegisterChecks(start);
                }
            });
    }

    private protected abstract void RegisterChecks(CompilationStartAnalysisContext start);
}
