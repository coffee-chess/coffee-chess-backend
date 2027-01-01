namespace CoffeeChess.Domain.UnitTests.Games.Game;

using CoffeeChess.Domain.Games.AggregatesRoots;

public sealed class AcceptDrawOffer_WhenOpponentOffersDraw_EndsGame
{
    [Test]
    [DisplayName("accepting a draw offer ends the game")]
    public async Task Check()
    {
        // Given
        var game = new Game("game-1", "white", "black", TimeSpan.FromMinutes(5), TimeSpan.Zero);
        game.OfferADraw("white");
        // When
        game.AcceptDrawOffer("black");
        // Then
        await Assert
            .That(game.IsOver)
            .IsTrue();
    }
}
