using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingFileName_RequiresMatchingClassName
{
    [Test]
    [Arguments("Increment_WhenCalled_IncreasesValue", "")]
    [Arguments("Increment_WhenCalled_ChangesValue", "CC2001")]
    [DisplayName("a test class must match its file name")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestClassAnalyzer();
        var code = TestSource.Create(name: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
