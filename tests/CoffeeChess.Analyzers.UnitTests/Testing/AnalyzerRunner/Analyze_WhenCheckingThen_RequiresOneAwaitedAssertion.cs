using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingThen_RequiresOneAwaitedAssertion
{
    [Test]
    [Arguments("await Assert.That(counter.Value).IsEqualTo(1);", "")]
    [Arguments("await Assert.That(counter.Value).IsNotEqualTo(0);", "")]
    [Arguments("await Task.CompletedTask;", "CC2009")]
    [Arguments("var n = 1; await Assert.That(counter.Value).IsEqualTo(n);", "CC2009")]
    [Arguments("await Assert.That(counter.Value).IsEqualTo(1).And.IsNotEqualTo(0);", "CC2009")]
    [Arguments("await Assert.That(1).IsEqualTo(1); await Assert.That(2).IsEqualTo(2);", "CC2009")]
    [DisplayName("then contains one awaited Assert.That chain")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestAssertionAnalyzer();
        var code = TestSource.Create(assertion: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
