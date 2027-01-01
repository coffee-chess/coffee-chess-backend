namespace CoffeeChess.Domain.Chats.ValueObjects;

public readonly record struct ChatMessage(
    string Username,
    string Message);
