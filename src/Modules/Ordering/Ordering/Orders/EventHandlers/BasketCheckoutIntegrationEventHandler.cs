using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Orders.Dtos;
using Ordering.Orders.Features.CreateOrder;
using Shared.Messaging.Events;

namespace Ordering.Orders.EventHandlers
{
    public class BasketCheckoutIntegrationEventHandler(
        ISender sender,
        ILogger<BasketCheckoutIntegrationEventHandler> logger)
        : IConsumer<BasketCheckoutEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            var checkout = context.Message;
            logger.LogInformation(
                "Integration event handled: {IntegrationEvent}",
                nameof(BasketCheckoutEvent));

            var command = MapToCreateOrderCommand(checkout);
            await sender.Send(command, context.CancellationToken);
        }

        private static CreateOrderCommand MapToCreateOrderCommand(BasketCheckoutEvent checkout)
        {
            var addressDto = new AddressDto(
                checkout.FirstName,
                checkout.LastName,
                checkout.EmailAddress,
                checkout.AddressLine,
                checkout.Country,
                checkout.State,
                checkout.ZipCode);
            var paymentDto = new PaymentDto(
                checkout.CardName,
                checkout.CardNumber,
                checkout.Expiration,
                checkout.Cvv,
                checkout.PaymentMethod);
            var orderId = Guid.NewGuid();

            var orderDto = new OrderDto(
                Id: orderId,
                CustomerId: checkout.CustomerId,
                OrderName: checkout.UserName,
                ShippingAddress: addressDto,
                BillingAddress: addressDto,
                Payment: paymentDto,
                Items: checkout.Items
                    .Select(item => new OrderItemDto(
                        orderId,
                        item.ProductId,
                        item.Quantity,
                        item.Price))
                    .ToList());

            return new CreateOrderCommand(orderDto);
        }
    }
}
