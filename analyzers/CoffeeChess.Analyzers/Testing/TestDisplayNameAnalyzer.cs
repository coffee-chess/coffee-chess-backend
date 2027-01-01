using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestDisplayNameAnalyzer() : TestRuleAnalyzer(Error(
    "CC2005",
    "Use a display name starting with a lowercase English letter and ending without a period"))
{
    private protected override void Check(UnitTest test)
    {
        var display = test.Attribute("DisplayName");
        if (display != null && (test.DisplayName is not { Length: > 0 } name || name[0] is < 'a' or > 'z' || name
            .TrimEnd()
            .EndsWith(".", StringComparison.Ordinal)))
        {
            var syntax = display.ApplicationSyntaxReference?.GetSyntax(test.Context.CancellationToken);
            Report(test, syntax?.GetLocation());
        }
    }
}
