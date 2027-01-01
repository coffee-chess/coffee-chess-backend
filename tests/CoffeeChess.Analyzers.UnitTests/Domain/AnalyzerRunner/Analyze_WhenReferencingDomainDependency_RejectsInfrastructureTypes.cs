namespace CoffeeChess.Analyzers.UnitTests.Domain.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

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
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, code, dependency);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
