using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenCallReachesLineLimit_IncludesClosingPunctuation
{
    [Test]
    [Arguments(139, "")]
    [Arguments(140, "")]
    [Arguments(141, "CC1001, CC1001")]
    [DisplayName("the 140 character limit includes indentation and punctuation")]
    public async Task Check(int length, string expected)
    {
        // Given
        var analyzer = new ArgumentWrappingAnalyzer();
        const string prefix = "class C { int F() => System.Math.Max(";
        const string suffix = "1, 2); }";
        var padding = new string(' ', length - prefix.Length - suffix.Length);
        var code = padding + prefix + suffix;
        // When
        var diagnostics = await Runner.Analyze(analyzer, code);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
