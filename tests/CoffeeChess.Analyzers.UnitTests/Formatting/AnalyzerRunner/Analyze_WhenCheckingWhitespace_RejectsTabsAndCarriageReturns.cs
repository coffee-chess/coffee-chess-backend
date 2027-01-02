using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenCheckingWhitespace_RejectsTabsAndCarriageReturns
{
    [Test]
    [Arguments("class C\n{\n    int x;\n}", "")]
    [Arguments("class C\r\n{}", "CC1011")]
    [Arguments("class C\n{\n\tint x;\n}", "CC1011")]
    [DisplayName("indentation uses spaces and line endings use LF")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new WhitespaceAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
