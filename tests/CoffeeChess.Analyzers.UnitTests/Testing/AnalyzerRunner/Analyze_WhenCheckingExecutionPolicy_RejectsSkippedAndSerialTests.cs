using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingExecutionPolicy_RejectsSkippedAndSerialTests
{
    [Test]
    [Arguments("[Test]", "")]
    [Arguments("[Test, Skip(\"reason\")]", "CC2004")]
    [Arguments("[Test, NotInParallel]", "CC2004")]
    [DisplayName("unit tests must run without skip or parallelism restrictions")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestExecutionAnalyzer();
        var code = TestSource.Create(attributes: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
