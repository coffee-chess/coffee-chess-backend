using System.Linq;
using Microsoft.CodeAnalysis;

namespace CoffeeChess.Analyzers;

internal static class CommandTypes
{
    internal static bool IsCommand(INamedTypeSymbol type)
    {
        return type.ContainingNamespace
            .ToDisplayString()
            .Split('.')
            .Contains("Commands") &&
        type.AllInterfaces.Any(i => i.Name == "IRequest" && i.ContainingNamespace.ToDisplayString() == "MediatR");
    }
}
