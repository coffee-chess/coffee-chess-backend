using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAssertionAnalyzer() : TestRuleAnalyzer(Error(
    "CC2009",
    "Use one awaited Assert.That in Then, inline expected objects and avoid And or Or"))
{
    private protected override void Check(UnitTest test)
    {
        if (test.Sections is { } sections && TestAssertion.Parse(test, sections) is not { HasExpectedLocal: false })
        {
            Report(test, test.Method.Identifier.GetLocation());
        }
    }
}
