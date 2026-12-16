using Catalog.Products.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Messaging.Events;

namespace Catalog.Products.EventHandlers
{
    public class ProductChangedPriceEventHandler(
        IBus bus,
        ILogger<ProductChangedPriceEventHandler> logger)
        : INotificationHandler<ProductChangedPriceEvent>
    {
        public async Task Handle(ProductChangedPriceEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Domain Event handled: {DomainEvent}", notification.GetType().Name);

            var integrationEvent = new ProductPriceChangedIntegrationEvent
            {
                ProductId = notification.Product.Id,
                Name = notification.Product.Name,
                Category = notification.Product.Category,
                Description = notification.Product.Description,
                ImagFile = notification.Product.ImagFile,
                Price = notification.Product.Price
            };

            await bus.Publish(integrationEvent, cancellationToken);
        }
    }
}
