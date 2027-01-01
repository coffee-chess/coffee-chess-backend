namespace CoffeeChess.Domain.UnitTests.Games.Game;

using CoffeeChess.Domain.Games.AggregatesRoots;

public sealed class AcceptDrawOffer_WhenOpponentOffersDraw_EndsGame
{
    [Test]
    [DisplayName("Accepting a draw offer ends the game.")]
    public async Task Check()
    {
        var game = new Game("game-1", "white", "black", TimeSpan.FromMinutes(5), TimeSpan.Zero, DateTime.UnixEpoch);
        game.OfferADraw("white");

        game.AcceptDrawOffer("black");

        await Assert.That(game.IsOver).IsTrue();
    }
}
