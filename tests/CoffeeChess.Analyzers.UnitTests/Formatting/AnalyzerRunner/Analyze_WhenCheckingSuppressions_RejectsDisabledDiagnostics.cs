using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

public sealed class Analyze_WhenCheckingSuppressions_RejectsDisabledDiagnostics
{
    [Test]
    [Arguments("#pragma warning disable", "CC1016")]
    [Arguments("#pragma warning disable CC1016", "CC1016")]
    [Arguments("#pragma warning restore CC1016", "")]
    [Arguments("[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(\"CoffeeChess\", \"CC1016\")]", "CC1016")]
    [Arguments("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"CoffeeChess\", \"CC1016\")] class C {}", "CC1016")]
    [Arguments("using A = System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute; [A(\"x\", \"y\")] class C {}", "CC1016")]
    [Arguments("class C { string S = \"#pragma warning disable\"; }", "")]
    [DisplayName("diagnostics cannot be suppressed by directives or attributes")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new DiagnosticSuppressionAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
