using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAssertionAnalyzer() : TestRuleAnalyzer(Error(
    "CC2009",
    "Use only one awaited Assert.That chain in Then without And or Or"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private void Check(UnitTest test)
    {
        if (test.Sections is { } sections && TestAssertion.Parse(test, sections) == null)
        {
            Report(test, test.Method.Identifier.GetLocation());
        }
    }
}
