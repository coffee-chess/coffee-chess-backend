using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenDeclaringClass_RequiresSeparateBraceLines
{
    [Test]
    [Arguments("class C\n{\n}", "")]
    [Arguments("class C {\n}", "CC1008")]
    [DisplayName("class braces belong on separate lines")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new BlockBracesAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
