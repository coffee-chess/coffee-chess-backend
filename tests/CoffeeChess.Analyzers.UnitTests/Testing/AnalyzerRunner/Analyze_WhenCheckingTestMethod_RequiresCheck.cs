namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenCheckingTestMethod_RequiresCheck
{
    [Test]
    [Arguments("Check", "")]
    [Arguments("Run", "CC2003")]
    [DisplayName("test methods are named Check")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestMethodAnalyzer();
        var code = TestSource.Create(method: source);
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
