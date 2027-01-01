using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ValueObjectImmutabilityAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3007", "Keep value objects immutable");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSymbolAction(Check, SymbolKind.NamedType);
    }

    private static void Check(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.IsImplicitlyDeclared || type.TypeKind is not (TypeKind.Class or TypeKind.Struct))
        {
            return;
        }
        if (!type.ContainingNamespace
            .ToDisplayString()
            .Split('.')
            .Contains("ValueObjects"))
        {
            return;
        }
        foreach (var member in DomainTypes.MutableMembers(type))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, member.Locations[0]));
        }
    }
}
