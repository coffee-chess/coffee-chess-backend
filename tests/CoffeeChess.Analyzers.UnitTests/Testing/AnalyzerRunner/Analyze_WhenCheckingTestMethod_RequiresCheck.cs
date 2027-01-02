using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingTestMethod_RequiresCheck
{
    [Test]
    [Arguments("Check", "")]
    [Arguments("Run", "CC2003")]
    [DisplayName("test methods are named Check")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestMethodAnalyzer();
        var code = TestSource.Create(method: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
