using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AsyncSuffixAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1014", "Remove the Async suffix from project-owned methods");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(Check, SyntaxKind.MethodDeclaration, SyntaxKind.LocalFunctionStatement);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var method = context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) as IMethodSymbol;
        if (method == null || !method.Name.EndsWith("Async", StringComparison.Ordinal))
        {
            return;
        }
        if (method.MethodKind != MethodKind.LocalFunction && IsExternalContract(method))
        {
            return;
        }
        context.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0]));
    }

    private static bool IsExternalContract(IMethodSymbol method)
    {
        if (method.OverriddenMethod is { } parent && IsExternal(parent))
        {
            return true;
        }
        if (method.ExplicitInterfaceImplementations.Any(IsExternal))
        {
            return true;
        }
        var type = method.ContainingType;
        return type.AllInterfaces
            .Where(IsExternal)
            .SelectMany(i => i.GetMembers(method.Name))
            .Any(member => SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(member), method));
    }

    private static bool IsExternal(ISymbol symbol)
    {
        return !symbol.ContainingAssembly.Name.StartsWith("CoffeeChess.", StringComparison.Ordinal);
    }
}
