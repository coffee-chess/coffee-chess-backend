using CoffeeChess.Application.Songs.ReadModels;

namespace CoffeeChess.Application.Songs.Repositories.Interfaces;

public interface ISongRepository
{
    public Task Add(SongReadModel song, CancellationToken cancellationToken = default);

    public Task<SongReadModel?> GetById(string songId, CancellationToken cancellationToken = default);

    public IAsyncEnumerable<SongReadModel> GetAll(CancellationToken cancellationToken = default);
}
