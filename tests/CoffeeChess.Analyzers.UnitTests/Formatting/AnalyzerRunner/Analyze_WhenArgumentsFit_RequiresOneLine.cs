using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenArgumentsFit_RequiresOneLine
{
    [Test]
    [Arguments("class C { int F() => System.Math.Max(1, 2); }", "")]
    [Arguments("class C { int F() => System.Math.Max(1,\n    2); }", "CC1001")]
    [DisplayName("short argument lists stay on one line")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new ArgumentWrappingAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
