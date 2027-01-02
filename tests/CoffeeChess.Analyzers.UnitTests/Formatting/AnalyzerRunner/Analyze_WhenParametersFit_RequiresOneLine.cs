using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenParametersFit_RequiresOneLine
{
    [Test]
    [Arguments("class C { void F(int a, int b) {} }", "")]
    [Arguments("class C { void F(int a,\n    int b) {} }", "CC1002")]
    [DisplayName("short parameter lists stay on one line")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new ParameterWrappingAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
