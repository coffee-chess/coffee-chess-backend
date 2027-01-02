using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Expressions.AnalyzerRunner;

public sealed class Analyze_WhenQualifyingMember_PreservesDisambiguation
{
    [Test]
    [Arguments("class C { int x; void F(int x) { this.x = x; } }", "")]
    [Arguments("class C { int x; int F() => this.x; }", "CC1006")]
    [DisplayName("this qualification is required only when it changes the binding")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new RedundantThisAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
