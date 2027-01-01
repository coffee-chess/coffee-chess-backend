using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AssertionTargetAnalyzer() : TestRuleAnalyzer(Error(
    "CC2010",
    "Assert a scalar, value object or domain event instead of an entire entity"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private static bool Allowed(ITypeSymbol type)
    {
        return type.TypeKind == TypeKind.Enum ||
            type.SpecialType is >= SpecialType.System_Boolean and <= SpecialType.System_String ||
            type.ToDisplayString() is "System.Guid" or "System.TimeSpan" or "System.DateTimeOffset" or "System.DateTime" or "System.DateOnly" or "System.TimeOnly" ||
            type.ContainingNamespace?.ToDisplayString()
                .Split('.')
                .Contains("ValueObjects") == true ||
            type.ToDisplayString() == "CoffeeChess.Domain.Shared.Interfaces.IDomainEvent" ||
            type.AllInterfaces.Any(i => i.ToDisplayString() == "CoffeeChess.Domain.Shared.Interfaces.IDomainEvent");
    }

    private void Check(UnitTest test)
    {
        if (test.Sections is not { } sections || TestAssertion.Parse(test, sections) is not { ThrowsException: false } assertion)
        {
            return;
        }
        var type = test.Context.SemanticModel.GetTypeInfo(assertion.Actual, test.Context.CancellationToken).Type;
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
        {
            type = nullable.TypeArguments[0];
        }
        if (type != null && !Allowed(type))
        {
            Report(test, assertion.Actual.GetLocation());
        }
    }
}
