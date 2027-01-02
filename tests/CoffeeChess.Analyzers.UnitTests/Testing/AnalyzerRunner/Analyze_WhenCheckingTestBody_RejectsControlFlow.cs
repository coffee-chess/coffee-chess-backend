using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingTestBody_RejectsControlFlow
{
    [Test]
    [Arguments("counter.Increment();", "")]
    [Arguments("if (true) counter.Increment();", "CC2008")]
    [Arguments("while (false) counter.Increment();", "CC2008")]
    [Arguments("try { counter.Increment(); } catch { }", "CC2008")]
    [DisplayName("test steps are linear")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestControlFlowAnalyzer();
        var code = TestSource.Create(when: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
