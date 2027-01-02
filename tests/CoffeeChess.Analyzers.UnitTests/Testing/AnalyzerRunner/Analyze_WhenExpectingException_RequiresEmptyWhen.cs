using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenExpectingException_RequiresEmptyWhen
{
    [Test]
    [Arguments("", "")]
    [Arguments("counter.Increment();", "CC2011")]
    [DisplayName("exception tests exercise the member in the assertion delegate")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestedMemberAnalyzer();
        var code = TestSource.Create(when: source, assertion: "await Assert.That(() => counter.Increment()).Throws<System.Exception>();");
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
