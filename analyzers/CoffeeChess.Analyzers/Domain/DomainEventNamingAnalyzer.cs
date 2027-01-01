using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DomainEventNamingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3004", "End event names with a verb from event-verbs.txt");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterCompilationStartAction(
            start =>
            {
                var verbs = start.Options.AdditionalFiles.FirstOrDefault(
                    file => file.Path.EndsWith("event-verbs.txt", StringComparison.Ordinal))
                    ?.GetText(start.CancellationToken)?.Lines
                        .Select(
                            line => line
                                .ToString()
                                .Trim())
                        .Where(word => word.Length > 0)
                        .ToArray();
                start.RegisterSymbolAction(c => Check(c, verbs), SymbolKind.NamedType);
            });
    }

    private static void Check(SymbolAnalysisContext context, string[]? verbs)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (DomainTypes.IsEvent(type) && (verbs == null || !verbs.Any(
            v => type.Name.Length > v.Length && type.Name.EndsWith(v, StringComparison.Ordinal))))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0]));
        }
    }
}
