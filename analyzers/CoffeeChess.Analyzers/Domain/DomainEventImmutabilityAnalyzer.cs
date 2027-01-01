using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DomainEventImmutabilityAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3001", "Declare domain events as immutable records");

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
        if (!DomainTypes.IsEvent(type))
        {
            return;
        }
        if (!type.IsRecord)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0]));
        }
        foreach (var member in DomainTypes.MutableMembers(type))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, member.Locations[0]));
        }
    }
}
