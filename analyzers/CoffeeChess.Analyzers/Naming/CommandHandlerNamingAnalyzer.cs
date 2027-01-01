using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CommandHandlerNamingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC3006", "End command handler names with CommandHandler");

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
        if (!type.Name.EndsWith("CommandHandler", StringComparison.Ordinal) &&
            type.AllInterfaces.Any(
                i => i.Name == "IRequestHandler" && i.ContainingNamespace.ToDisplayString() == "MediatR" &&
                i.TypeArguments.FirstOrDefault() is INamedTypeSymbol request && CommandTypes.IsCommand(request)))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0]));
        }
    }
}
