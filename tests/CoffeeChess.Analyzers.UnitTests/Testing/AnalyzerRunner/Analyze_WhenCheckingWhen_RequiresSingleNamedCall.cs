using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingWhen_RequiresSingleNamedCall
{
    [Test]
    [Arguments("counter.Increment();", "")]
    [Arguments("", "CC2011")]
    [Arguments("counter.Increment(); counter.Increment();", "CC2011")]
    [Arguments("counter.ToString();", "CC2011")]
    [Arguments("System.Action action = () => counter.Increment();", "CC2011")]
    [DisplayName("when exercises the named member exactly once")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestedMemberAnalyzer();
        var code = TestSource.Create(when: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
