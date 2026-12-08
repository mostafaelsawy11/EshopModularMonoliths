using Catalog.Products.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Catalog.Products.EventHandlers
{
    public class ProductChangedPriceEventHandler(ILogger<ProductChangedPriceEventHandler> logger)
        : INotificationHandler<ProductChangedPriceEvent>
    {
        public Task Handle(ProductChangedPriceEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Domain Event: {DomainEvent}", notification.GetType().Name);
            return Task.CompletedTask;
        }
    {
    }
}
