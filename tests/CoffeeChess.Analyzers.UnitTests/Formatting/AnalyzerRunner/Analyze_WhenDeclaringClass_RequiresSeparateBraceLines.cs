namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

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
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
