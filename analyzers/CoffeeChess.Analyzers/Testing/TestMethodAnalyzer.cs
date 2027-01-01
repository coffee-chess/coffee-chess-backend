using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestMethodAnalyzer() : TestRuleAnalyzer(Error(
    "CC2003",
    "Use [Test], [DisplayName] and public async Task Check() with parameters only for data-driven tests"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private static bool IsDataSource(AttributeData attribute)
    {
        return attribute.AttributeClass?.AllInterfaces.Any(i => i.ToDisplayString() == "TUnit.Core.IDataSourceAttribute") == true;
    }

    private void Check(UnitTest test)
    {
        var method = test.Symbol;
        if (method.Name != "Check" || method.DeclaredAccessibility != Accessibility.Public || !method.IsAsync ||
            method.IsStatic || method.IsGenericMethod || method.ReturnType.ToDisplayString() != "System.Threading.Tasks.Task" ||
            test.Method.Body == null || test.Attribute("Test") == null || test.Attribute("DisplayName") == null ||
            (method.Parameters.Length > 0 && !method
                .GetAttributes()
                .Any(IsDataSource)))
        {
            Report(test, test.Method.Identifier.GetLocation());
        }
    }
}
