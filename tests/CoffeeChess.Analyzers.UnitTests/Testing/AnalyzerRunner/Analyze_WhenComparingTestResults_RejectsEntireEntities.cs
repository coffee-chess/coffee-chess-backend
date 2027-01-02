using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenComparingTestResults_RejectsEntireEntities
{
    [Test]
    [Arguments("counter.Value", "")]
    [Arguments("counter", "CC2010")]
    [DisplayName("assertions compare observable values instead of whole entities")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new AssertionTargetAnalyzer();
        var code = TestSource.Create(assertion: $"await Assert.That({source}).IsEqualTo({source});");
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
