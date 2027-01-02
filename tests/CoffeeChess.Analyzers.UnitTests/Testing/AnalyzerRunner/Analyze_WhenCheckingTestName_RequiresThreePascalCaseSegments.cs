using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingTestName_RequiresThreePascalCaseSegments
{
    [Test]
    [Arguments("Increment_WhenCalled_IncreasesValue", "")]
    [Arguments("Increment_IncreasesValue", "CC2002")]
    [Arguments("Increment_Whencalled_IncreasesValue", "CC2002")]
    [Arguments("Increment_WhenCalled_increasesValue", "CC2002")]
    [DisplayName("test names describe a member, condition and outcome")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestClassNamingAnalyzer();
        var code = TestSource.Create(name: source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
