using CoffeeChess.Application.Games.ReadModels;

namespace CoffeeChess.Application.Games.Repositories.Interfaces;

public interface ICompletedGameRepository
{
    public Task Add(CompletedGameReadModel game, CancellationToken cancellationToken = default);

    public Task<CompletedGameReadModel?> GetById(string gameId, CancellationToken cancellationToken = default);

    public Task<int> GetCompletedGamesCountForPlayer(string playerId, CancellationToken cancellationToken = default);

    public Task<IReadOnlyList<CompletedGameReadModel>> GetCompletedGamesForPlayer(
        string playerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
