using System;
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestDisplayNameUniquenessAnalyzer() : TestRuleAnalyzer(Error(
    "CC2006",
    "Use a unique display name for each test of the same type"))
{
    private protected override Action<UnitTest> CreateCheck()
    {
        var names = new ConcurrentDictionary<(string Target, string Name), byte>();
        return test =>
        {
            if (test.DisplayName is { } name && !names.TryAdd((test.Target, name), 0))
            {
                Report(test, test.Method.Identifier.GetLocation());
            }
        };
    }
}
