using CoffeeChess.Application.Games.Services.Interfaces;
using CoffeeChess.Application.Shared.Exceptions;
using CoffeeChess.Domain.Games.Events;
using CoffeeChess.Domain.Players.AggregatesRoots;
using CoffeeChess.Domain.Players.Repositories.Interfaces;
using MediatR;

namespace CoffeeChess.Application.Games.EventHandlers;

public class DrawOfferSentEventHandler(
    IPlayerRepository playerRepository,
    IGameEventNotifierService notifier) : INotificationHandler<DrawOfferSent>
{
    public async Task Handle(DrawOfferSent notification, CancellationToken cancellationToken)
    {
        var sender = await playerRepository.GetById(notification.SenderId, cancellationToken);
        if (sender is null)
        {
            throw new NotFoundException(nameof(Player), notification.SenderId);
        }
        var receiver = await playerRepository.GetById(notification.ReceiverId, cancellationToken);
        if (receiver is null)
        {
            throw new NotFoundException(nameof(Player), notification.ReceiverId);
        }
        var message = $"{sender.Name} offers a draw";
        await notifier.NotifyDrawOfferSent(message, sender.Id, receiver.Id, cancellationToken);
    }
}
