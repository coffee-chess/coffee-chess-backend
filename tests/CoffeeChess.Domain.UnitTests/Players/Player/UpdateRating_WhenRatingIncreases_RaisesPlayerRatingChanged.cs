namespace CoffeeChess.Domain.UnitTests.Players.Player;

using CoffeeChess.Domain.Players.AggregatesRoots;
using CoffeeChess.Domain.Players.Events;

public sealed class UpdateRating_WhenRatingIncreases_RaisesPlayerRatingChanged
{
    [Test]
    [DisplayName("A rating increase raises an event with the old and new ratings.")]
    public async Task Check()
    {
        var player = new Player("player-1", "Alice", 1200);

        player.UpdateRating(1250);

        var expected = new PlayerRatingChanged("player-1", 1200, 1250);
        await Assert.That(player.DomainEvents.Single()).IsEqualTo(expected);
    }
}
