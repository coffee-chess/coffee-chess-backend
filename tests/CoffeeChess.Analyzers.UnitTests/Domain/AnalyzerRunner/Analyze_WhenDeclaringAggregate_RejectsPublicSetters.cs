using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

public sealed class Analyze_WhenDeclaringAggregate_RejectsPublicSetters
{
    [Test]
    [Arguments("private set;", "")]
    [Arguments("init;", "")]
    [Arguments("set;", "CC3002")]
    [DisplayName("aggregates may expose private setters but no public setters")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new AggregateStateAnalyzer();
        const string contract = "namespace CoffeeChess.Domain.Shared.Abstractions { public abstract class AggregateRoot<T> {} }";
        var code = "class Game : CoffeeChess.Domain.Shared.Abstractions.AggregateRoot<int> { public int Id { get; " + source + " } }";
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, contract);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
