using System;
using Microsoft.CodeAnalysis;

namespace CoffeeChess.Analyzers;

public abstract class TestRuleAnalyzer(
    DiagnosticDescriptor rule) : TestAnalyzer(rule)
{
    private protected sealed override Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private protected abstract void Check(UnitTest test);
}
