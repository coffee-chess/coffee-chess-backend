namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenComparingExpectedObject_RequiresInlineConstruction
{
    [Test]
    [Arguments("new System.TimeSpan(1)", "")]
    [Arguments("other", "CC2009")]
    [DisplayName("expected objects are constructed in the assertion")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestAssertionAnalyzer();
        var code = TestSource.Create(
            given: "var counter = new Counter(); var other = new System.TimeSpan(1);",
            assertion: $"await Assert.That(new System.TimeSpan(counter.Value)).IsEqualTo({source});");
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
