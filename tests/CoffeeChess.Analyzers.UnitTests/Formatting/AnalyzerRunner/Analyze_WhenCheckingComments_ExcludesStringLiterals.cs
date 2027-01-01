namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenCheckingComments_ExcludesStringLiterals
{
    [Test]
    [Arguments("class C { string Url = \"https://example.org\"; }", "")]
    [Arguments("// comment\nclass C {}", "CC1005")]
    [Arguments("/* comment */ class C {}", "CC1005")]
    [Arguments("/// docs\nclass C {}", "CC1005")]
    [Arguments("#if false\n// hidden\n#endif\nclass C {}", "CC1005")]
    [DisplayName("only actual comments are prohibited")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new CommentsAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
