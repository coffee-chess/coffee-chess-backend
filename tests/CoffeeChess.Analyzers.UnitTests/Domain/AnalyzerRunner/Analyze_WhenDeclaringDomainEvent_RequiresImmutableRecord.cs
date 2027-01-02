using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

public sealed class Analyze_WhenDeclaringDomainEvent_RequiresImmutableRecord
{
    [Test]
    [Arguments("record GameEnded(int Id) : IDomainEvent;", "")]
    [Arguments("class GameEnded : IDomainEvent {}", "CC3001")]
    [Arguments("record GameEnded : IDomainEvent { public int Id { get; set; } }", "CC3001")]
    [DisplayName("domain events must be immutable records")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new DomainEventImmutabilityAnalyzer();
        const string contract = "namespace CoffeeChess.Domain.Shared.Interfaces { public interface IDomainEvent {} }";
        var code = "using CoffeeChess.Domain.Shared.Interfaces; " + source;
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, contract);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
