namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenCheckingTestClass_RequiresOneSealedClassPerFile
{
    [Test]
    [Arguments("public sealed", "")]
    [Arguments("public", "CC2001")]
    [Arguments("internal sealed", "CC2001")]
    [DisplayName("one sealed test class matches the file name")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestClassAnalyzer();
        var code = TestSource
            .Create()
            .Replace("public sealed", source);
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
