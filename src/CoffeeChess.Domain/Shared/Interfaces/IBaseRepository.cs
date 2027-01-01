namespace CoffeeChess.Domain.Shared.Interfaces;

public interface IBaseRepository<T>
{
    public Task<T?> GetById(string id, CancellationToken cancellationToken = default);

    public Task Add(T entity, CancellationToken cancellationToken = default);

    public Task Delete(T entity, CancellationToken cancellationToken = default);

    public Task SaveChanges(T entity, CancellationToken cancellationToken = default);
}
