using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

public abstract class RuleAnalyzer : DiagnosticAnalyzer
{
    public sealed override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        Register(context);
    }

    protected static DiagnosticDescriptor Error(string id, string message)
    {
        return new(id, message, message, "CoffeeChess", DiagnosticSeverity.Error, true);
    }

    protected abstract void Register(AnalysisContext context);
}
