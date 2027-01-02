using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingDisplayName_RequiresSentenceFragment
{
    [Test]
    [Arguments("increments the counter", "")]
    [Arguments("Increments the counter", "CC2005")]
    [Arguments("increments the counter.", "CC2005")]
    [Arguments("", "CC2005")]
    [DisplayName("display names start in lowercase and omit the final period")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestDisplayNameAnalyzer();
        var code = TestSource.Create(display: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
