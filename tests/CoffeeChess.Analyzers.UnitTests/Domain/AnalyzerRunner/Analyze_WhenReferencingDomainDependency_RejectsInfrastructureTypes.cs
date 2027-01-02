using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

public sealed class Analyze_WhenReferencingDomainDependency_RejectsInfrastructureTypes
{
    [Test]
    [Arguments("CoffeeChess.Domain", "")]
    [Arguments("CoffeeChess.Infrastructure", "CC3008")]
    [DisplayName("the domain cannot reference infrastructure types")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new InfrastructureDependencyAnalyzer();
        var dependency = $"namespace {source} {{ public class Store {{}} }}";
        var code = $"class Game {{ {source}.Store store; }}";
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, dependency);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
