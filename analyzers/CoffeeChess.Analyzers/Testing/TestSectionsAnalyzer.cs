using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestSectionsAnalyzer() : TestRuleAnalyzer(Error(
    "CC2007",
    "Use only // Given, // When and // Then, in order on separate lines"))
{
    private protected override void Check(UnitTest test)
    {
        if (test.Method.Body != null && test.Sections == null)
        {
            Report(test, test.Method.Identifier.GetLocation());
        }
    }
}
