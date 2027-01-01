using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

internal sealed class UnitTest(
    SyntaxNodeAnalysisContext context,
    TypeDeclarationSyntax type,
    MethodDeclarationSyntax method,
    IMethodSymbol symbol)
{
    internal SyntaxNodeAnalysisContext Context { get; } = context;

    internal TypeDeclarationSyntax Type { get; } = type;

    internal MethodDeclarationSyntax Method { get; } = method;

    internal IMethodSymbol Symbol { get; } = symbol;

    internal TestSections? Sections => Method.Body == null ? null : TestSections.Parse(Method.Body);

    internal string? DisplayName => Attribute("DisplayName")?.ConstructorArguments.FirstOrDefault().Value as string;

    internal string Target => Symbol.ContainingNamespace.Name;

    internal string Member => Type.Identifier.ValueText.Split('_')[0];

    internal static UnitTest? TryCreate(SyntaxNodeAnalysisContext context)
    {
        var type = (TypeDeclarationSyntax)context.Node;
        foreach (var method in type.Members.OfType<MethodDeclarationSyntax>())
        {
            var symbol = context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken);
            if (symbol == null)
            {
                continue;
            }
            var test = new UnitTest(context, type, method, symbol);
            if (symbol.Name == "Check" || test.Attribute("Test") != null ||
                test.Attribute("DisplayName") != null || type.Identifier.ValueText.Contains("_When"))
            {
                return test;
            }
        }
        return null;
    }

    internal AttributeData? Attribute(string name)
    {
        return Symbol
            .GetAttributes()
            .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == "TUnit.Core." + name + "Attribute");
    }
}
