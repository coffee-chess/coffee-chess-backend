using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingTwoDisplayNames_RequiresDistinctDescriptions
{
    [Test]
    [Arguments("updates the counter", "")]
    [Arguments("increment increases the value", "CC2006")]
    [DisplayName("tests of one type have distinct descriptions")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestDisplayNameUniquenessAnalyzer();
        var first = TestSource.Create();
        var second = TestSource.Create(name: "Increment_WhenPositive_IncreasesValue", display: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, first, second, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
