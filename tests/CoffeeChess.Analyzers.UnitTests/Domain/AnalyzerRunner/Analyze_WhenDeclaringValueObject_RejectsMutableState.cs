using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

public sealed class Analyze_WhenDeclaringValueObject_RejectsMutableState
{
    [Test]
    [Arguments("readonly record struct Rating(int Value);", "")]
    [Arguments("record struct Rating(int Value);", "CC3007")]
    [Arguments("class Rating { public int Value; }", "CC3007")]
    [Arguments("class Rating { public int[] Values { get; } }", "CC3007")]
    [DisplayName("value objects must protect their state")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new ValueObjectImmutabilityAnalyzer();
        var code = "namespace Games.ValueObjects; " + source;
        // When
        var diagnostics = await Runner.Analyze(analyzer, code);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
