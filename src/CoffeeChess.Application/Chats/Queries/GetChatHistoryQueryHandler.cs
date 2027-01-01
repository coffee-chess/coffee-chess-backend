using CoffeeChess.Application.Chats.ReadModels;
using CoffeeChess.Application.Chats.Repositories.Interfaces;
using CoffeeChess.Application.Shared.Exceptions;
using CoffeeChess.Domain.Chats.AggregatesRoots;
using CoffeeChess.Domain.Games.AggregatesRoots;
using MediatR;

namespace CoffeeChess.Application.Chats.Queries;

public class GetChatHistoryQueryHandler(
    IChatHistoryRepository chatHistoryRepository) : IRequestHandler<GetChatHistoryQuery, ChatHistoryReadModel>
{
    public async Task<ChatHistoryReadModel> Handle(GetChatHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await chatHistoryRepository.GetById(request.GameId, cancellationToken);
        if (history is null)
        {
            throw new NotFoundException($"{nameof(Chat)} for {nameof(Game)} with ID \"{request.GameId}\" was not found.");
        }
        return history;
    }
}
