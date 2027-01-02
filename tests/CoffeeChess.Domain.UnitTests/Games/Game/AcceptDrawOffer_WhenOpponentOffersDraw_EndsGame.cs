using GameEntity = CoffeeChess.Domain.Games.AggregatesRoots.Game;

namespace CoffeeChess.Domain.UnitTests.Games.Game;

public sealed class AcceptDrawOffer_WhenOpponentOffersDraw_EndsGame
{
    [Test]
    [DisplayName("accepting a draw offer ends the game")]
    public async Task Check()
    {
        // Given
        var game = new GameEntity("game-1", "white", "black", TimeSpan.FromMinutes(5), TimeSpan.Zero);
        game.OfferADraw("white");
        // When
        game.AcceptDrawOffer("black");
        // Then
        await Assert
            .That(game.IsOver)
            .IsTrue();
    }
}
