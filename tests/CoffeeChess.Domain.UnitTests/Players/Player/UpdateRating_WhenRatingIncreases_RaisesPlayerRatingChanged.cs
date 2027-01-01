namespace CoffeeChess.Domain.UnitTests.Players.Player;

using CoffeeChess.Domain.Players.AggregatesRoots;
using CoffeeChess.Domain.Players.Events;

public sealed class UpdateRating_WhenRatingIncreases_RaisesPlayerRatingChanged
{
    [Test]
    [DisplayName("a rating increase raises an event with the old and new ratings")]
    public async Task Check()
    {
        // Given
        var player = new Player("player-1", "Alice", 1200);
        // When
        player.UpdateRating(1250);
        // Then
        await Assert
            .That(player.DomainEvents.Single())
            .IsEqualTo(new PlayerRatingChanged("player-1", 1200, 1250));
    }
}
