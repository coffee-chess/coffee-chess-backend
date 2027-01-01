using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestControlFlowAnalyzer() : TestRuleAnalyzer(Error(
    "CC2008",
    "Keep tests linear without conditions, loops or exception handling"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private void Check(UnitTest test)
    {
        if (test.Method.Body == null)
        {
            return;
        }
        foreach (var node in test.Method.Body.DescendantNodes())
        {
            if (node is IfStatementSyntax or ConditionalExpressionSyntax or SwitchStatementSyntax or SwitchExpressionSyntax
                or ForStatementSyntax or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax or TryStatementSyntax)
            {
                Report(
                    test,
                    node
                        .GetFirstToken()
                        .GetLocation());
            }
        }
    }
}
