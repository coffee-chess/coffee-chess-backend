using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenDeclaringConstraint_RequiresFourSpaceIndent
{
    [Test]
    [Arguments("class C<T>\n    where T : class {}", "")]
    [Arguments("class C<T> where T : class {}", "CC1009")]
    [Arguments("class C<T>\n  where T : class {}", "CC1009")]
    [DisplayName("generic constraints start on a new line with four spaces")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new ConstraintIndentationAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
