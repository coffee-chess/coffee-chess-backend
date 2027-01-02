using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenOrderingMethods_GroupsByReturnType
{
    [Test]
    [Arguments("using System.Threading.Tasks; class C { void A() {} Task B() => Task.CompletedTask; }", "")]
    [Arguments("using System.Threading.Tasks; class C { Task B() => Task.CompletedTask; void A() {} }", "CC1015")]
    [Arguments("using System.Threading.Tasks; class C { ValueTask<int> B() => default; void A() {} }", "CC1015")]
    [Arguments("using System.Threading.Tasks; class C { public Task B() => Task.CompletedTask; private void A() {} }", "")]
    [DisplayName("synchronous methods precede task-returning methods within a group")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new MethodOrderAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
