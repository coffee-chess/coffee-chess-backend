using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Naming.AnalyzerRunner;

public sealed class Analyze_WhenNamingCommandHandler_RequiresCommandHandlerSuffix
{
    [Test]
    [Arguments("MoveCommandHandler", "")]
    [Arguments("MoveHandler", "CC3006")]
    [DisplayName("command handler names end with CommandHandler")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new CommandHandlerNamingAnalyzer();
        const string contract = "namespace MediatR { public interface IRequest {} public interface IRequestHandler<T> {} }";
        const string command = "namespace Games.Commands; public record MoveCommand : MediatR.IRequest;";
        var code = $"class {source} : MediatR.IRequestHandler<Games.Commands.MoveCommand> {{}}";
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, command, contract);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
