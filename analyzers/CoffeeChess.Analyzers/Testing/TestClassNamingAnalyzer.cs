using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestClassNamingAnalyzer() : TestRuleAnalyzer(Error(
    "CC2002",
    "Name the test class Member_WhenCondition_ExpectedBehavior in PascalCase"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private void Check(UnitTest test)
    {
        if (!Regex.IsMatch(test.Type.Identifier.ValueText, "^[A-Z][a-zA-Z0-9]*_When[A-Z][a-zA-Z0-9]*_[A-Z][a-zA-Z0-9]*$"))
        {
            Report(test);
        }
    }
}
