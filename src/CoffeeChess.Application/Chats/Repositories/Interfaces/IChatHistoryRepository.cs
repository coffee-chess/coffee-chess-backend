using CoffeeChess.Application.Chats.ReadModels;

namespace CoffeeChess.Application.Chats.Repositories.Interfaces;

public interface IChatHistoryRepository
{
    public Task Add(ChatHistoryReadModel chatHistory, CancellationToken cancellationToken = default);

    public Task<ChatHistoryReadModel?> GetById(string gameId, CancellationToken cancellationToken = default);
}
