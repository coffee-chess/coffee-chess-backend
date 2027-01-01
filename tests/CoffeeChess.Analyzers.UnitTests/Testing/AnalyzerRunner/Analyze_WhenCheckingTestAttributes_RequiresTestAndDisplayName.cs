namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenCheckingTestAttributes_RequiresTestAndDisplayName
{
    [Test]
    [Arguments("[Test, DisplayName(\"valid name\")]", "")]
    [Arguments("[Test]", "CC2003")]
    [Arguments("[DisplayName(\"valid name\")]", "CC2003")]
    [Arguments("", "CC2003")]
    [DisplayName("tests require Test and DisplayName attributes")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestMethodAnalyzer();
        var code = TestSource.Create(attributes: source, display: null);
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
