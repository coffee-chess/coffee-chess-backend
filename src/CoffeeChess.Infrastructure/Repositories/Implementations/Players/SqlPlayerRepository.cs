using CoffeeChess.Domain.Players.AggregatesRoots;
using CoffeeChess.Domain.Players.Repositories.Interfaces;
using CoffeeChess.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoffeeChess.Infrastructure.Repositories.Implementations.Players;

public class SqlPlayerRepository(
    ApplicationDbContext dbContext,
    IMediator mediator) : IPlayerRepository
{
    public async Task<Player?> GetById(string id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Players.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task Add(Player entity, CancellationToken cancellationToken = default)
    {
        await dbContext.Players.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Delete(Player entity, CancellationToken cancellationToken = default)
    {
        dbContext.Players.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChanges(Player entity, CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
        foreach (var @event in entity.DomainEvents)
        {
            await mediator.Publish(@event, cancellationToken);
        }
        entity.ClearDomainEvents();
    }
}
