using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Expressions.AnalyzerRunner;

public sealed class Analyze_WhenCoalescingNull_RejectsOnlyThrowExpressions
{
    [Test]
    [Arguments("class C { string F(string s) => s ?? \"\"; }", "")]
    [Arguments("class C { string F(string s) => s ?? throw new System.Exception(); }", "CC1013")]
    [DisplayName("null coalescing allows a default value but rejects a throw expression")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new NullCoalescingThrowAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
