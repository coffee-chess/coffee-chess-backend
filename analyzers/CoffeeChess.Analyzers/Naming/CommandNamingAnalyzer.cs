using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CommandNamingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3005", "End command names with Command");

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
        if (CommandTypes.IsCommand(type) && !type.Name.EndsWith("Command", StringComparison.Ordinal))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0]));
        }
    }
}
