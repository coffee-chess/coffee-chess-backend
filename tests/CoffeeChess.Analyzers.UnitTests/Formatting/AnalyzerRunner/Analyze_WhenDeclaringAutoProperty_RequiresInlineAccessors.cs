namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenDeclaringAutoProperty_RequiresInlineAccessors
{
    [Test]
    [Arguments("class C { int P { get; set; } }", "")]
    [Arguments("class C { int P { get;\n    set; } }", "CC1010")]
    [DisplayName("auto-property accessors stay on one line")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new AutoPropertyAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
