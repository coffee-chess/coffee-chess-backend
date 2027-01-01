using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestExecutionAnalyzer() : TestRuleAnalyzer(Error("CC2004", "Remove Skip and NotInParallel from unit tests"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private void Check(UnitTest test)
    {
        var method = test.Symbol;
        foreach (var attribute in method
            .GetAttributes()
            .Concat(method.ContainingType.GetAttributes())
            .Concat(method.ContainingAssembly.GetAttributes()))
        {
            if (attribute.AttributeClass?.ToDisplayString() is "TUnit.Core.SkipAttribute" or "TUnit.Core.NotInParallelAttribute")
            {
                Report(test, attribute.ApplicationSyntaxReference?.GetSyntax(test.Context.CancellationToken).GetLocation());
            }
        }
    }
}
