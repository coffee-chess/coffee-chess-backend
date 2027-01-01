namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenCheckingMethodBody_RejectsEmptyLines
{
    [Test]
    [Arguments("class C { void F()\n{\n    return;\n} }", "")]
    [Arguments("class C { void F()\n{\n\n    return;\n} }", "CC1012")]
    [DisplayName("blank lines inside methods are forbidden")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new MethodBlankLinesAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
