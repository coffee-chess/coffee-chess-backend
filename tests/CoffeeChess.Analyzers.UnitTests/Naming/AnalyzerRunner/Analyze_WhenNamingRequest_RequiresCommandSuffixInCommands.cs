using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Naming.AnalyzerRunner;

public sealed class Analyze_WhenNamingRequest_RequiresCommandSuffixInCommands
{
    [Test]
    [Arguments("namespace Games.Commands; record MoveCommand : MediatR.IRequest;", "")]
    [Arguments("namespace Games.Commands; record Move : MediatR.IRequest;", "CC3005")]
    [Arguments("namespace Games.Queries; record Move : MediatR.IRequest;", "")]
    [DisplayName("requests in Commands end with Command")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new CommandNamingAnalyzer();
        const string contract = "namespace MediatR { public interface IRequest {} public interface IRequestHandler<T> {} }";
        // When
        var diagnostics = await Runner.Analyze(analyzer, source, contract);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
