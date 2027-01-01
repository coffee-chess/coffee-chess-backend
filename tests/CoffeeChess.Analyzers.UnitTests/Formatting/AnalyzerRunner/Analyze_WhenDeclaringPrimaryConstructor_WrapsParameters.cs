namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenDeclaringPrimaryConstructor_WrapsParameters
{
    [Test]
    [Arguments("class C(\n    int value);", "")]
    [Arguments("class C(int value);", "CC1004")]
    [Arguments("class C();", "")]
    [Arguments("class C(\n    int value)\n    : object;", "CC1004")]
    [DisplayName("primary constructor parameters start on separate lines")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new PrimaryConstructorAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
