namespace CoffeeChess.Domain.Games.ValueObjects;

public readonly record struct MoveInfo(
    San San,
    TimeSpan TimeAfterMove);
