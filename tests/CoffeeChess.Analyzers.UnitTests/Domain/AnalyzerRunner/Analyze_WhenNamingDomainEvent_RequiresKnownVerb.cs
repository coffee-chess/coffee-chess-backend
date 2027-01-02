using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

public sealed class Analyze_WhenNamingDomainEvent_RequiresKnownVerb
{
    [Test]
    [Arguments("record DrawAccepted : IDomainEvent;", "")]
    [Arguments("record RatingChanged : IDomainEvent;", "")]
    [Arguments("record Draw : IDomainEvent;", "CC3004")]
    [Arguments("record Changed : IDomainEvent;", "CC3004")]
    [DisplayName("event names end with a configured verb")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new DomainEventNamingAnalyzer();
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
