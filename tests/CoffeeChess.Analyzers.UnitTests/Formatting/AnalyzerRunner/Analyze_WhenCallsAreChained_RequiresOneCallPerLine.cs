using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenCallsAreChained_RequiresOneCallPerLine
{
    [Test]
    [Arguments("class C { string F(string s) => s\n    .Trim()\n    .ToUpper(); }", "")]
    [Arguments("class C { string F(string s) => s.Trim().ToUpper(); }", "CC1003, CC1003")]
    [Arguments("class C { string F(string s) => s.Trim(); }", "")]
    [Arguments("class C { string F() => Get().Trim(); string Get() => \"\"; }", "CC1003")]
    [DisplayName("each chained call starts on a new indented line")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new MethodChainingAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
