using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Naming.AnalyzerRunner;

public sealed class Analyze_WhenNamingAsyncMethod_PreservesExternalContracts
{
    [Test]
    [Arguments("class C { public void Save() {} }", "")]
    [Arguments("class C { public void SaveAsync() {} }", "CC1014")]
    [Arguments("class C : System.IAsyncDisposable { public System.Threading.Tasks.ValueTask DisposeAsync() => default; }", "")]
    [DisplayName("only external contracts may require an Async suffix")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new AsyncSuffixAnalyzer();
        // When
        var diagnostics = await Runner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
