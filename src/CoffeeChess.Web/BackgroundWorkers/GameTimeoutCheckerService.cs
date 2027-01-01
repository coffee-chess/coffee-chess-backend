using CoffeeChess.Domain.Games.Repositories.Interfaces;

namespace CoffeeChess.Web.BackgroundWorkers;

public class GameTimeoutCheckerService(
    IServiceProvider serviceProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = serviceProvider.CreateAsyncScope();
            var gameRepository = scope.ServiceProvider.GetRequiredService<IGameRepository>();
            await foreach (var game in gameRepository
                .GetFinishedByTimeoutGamesAsync()
                .WithCancellation(stoppingToken))
            {
                game.CheckTimeout(DateTime.UtcNow);
                await gameRepository.SaveChangesAsync(game, stoppingToken);
            }
            await Task.Delay(1000, stoppingToken);
        }
    }
}
