using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AggregateStateAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3002", "Do not expose an aggregate setter");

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
        for (var parent = type.BaseType; parent != null; parent = parent.BaseType)
        {
            if (parent.Name != "AggregateRoot" || parent.ContainingNamespace.ToDisplayString() != "CoffeeChess.Domain.Shared.Abstractions")
            {
                continue;
            }
            foreach (var property in type
                .GetMembers()
                .OfType<IPropertySymbol>())
            {
                if (!property.IsStatic && property.SetMethod is { DeclaredAccessibility: Accessibility.Public, IsInitOnly: false })
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rule, property.Locations[0]));
                }
            }
            break;
        }
    }
}
