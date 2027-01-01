using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace CoffeeChess.Analyzers;

internal static class DomainTypes
{
    internal static bool IsEvent(INamedTypeSymbol type)
    {
        return !type.IsAbstract && type.AllInterfaces.Any(
            i =>
            i.ToDisplayString() == "CoffeeChess.Domain.Shared.Interfaces.IDomainEvent");
    }

    internal static bool IsCommand(INamedTypeSymbol type)
    {
        return type.ContainingNamespace
            .ToDisplayString()
            .Split('.')
            .Contains("Commands") &&
        type.AllInterfaces.Any(i => i.Name == "IRequest" && i.ContainingNamespace.ToDisplayString() == "MediatR");
    }

    internal static IEnumerable<ISymbol> MutableMembers(INamedTypeSymbol type)
    {
        foreach (var member in type.GetMembers())
        {
            if (member.IsStatic || member.IsImplicitlyDeclared)
            {
                continue;
            }
            var mutable = member switch
            {
                IFieldSymbol f => !f.IsReadOnly || ExposesCollection(f, f.Type),
                IPropertySymbol p => p.SetMethod is { IsInitOnly: false } || ExposesCollection(p, p.Type),
                _ => false,
            };
            if (mutable)
            {
                yield return member;
            }
        }
    }

    private static bool ExposesCollection(ISymbol member, ITypeSymbol type)
    {
        if (member.DeclaredAccessibility == Accessibility.Private ||
            type.ContainingNamespace?.ToDisplayString() == "System.Collections.Immutable")
        {
            return false;
        }
        return type is IArrayTypeSymbol || IsMutableCollection(type) || type.AllInterfaces.Any(IsMutableCollection);
    }

    private static bool IsMutableCollection(ITypeSymbol type)
    {
        return type.OriginalDefinition.ToDisplayString() is "System.Collections.IList" or "System.Collections.IDictionary"
            or "System.Collections.Generic.ICollection<T>";
    }
}
