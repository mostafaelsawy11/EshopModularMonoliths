using Basket.Basket.Dtos;
using Basket.Basket.Exceptions;
using Basket.Basket.Models;
using Basket.Data;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shared.Messaging.Events;
using System.Text.Json;

namespace Basket.Basket.Features.CheckoutBasket
{
    public record CheckoutBasketCommand(BasketCheckoutDto BasketCheckout)
        : ICommand<CheckoutBasketResult>;

    public record CheckoutBasketResult(bool IsSuccess);

    public class CheckoutBasketCommandValidator : AbstractValidator<CheckoutBasketCommand>
    {
        public CheckoutBasketCommandValidator()
        {
            RuleFor(command => command.BasketCheckout)
                .NotNull()
                .WithMessage("BasketCheckoutDto can't be null");
            RuleFor(command => command.BasketCheckout.UserName)
                .NotEmpty()
                .WithMessage("UserName is required");
        }
    }

    internal class CheckoutBasketHandler(BasketDbContext dbContext)
        : ICommandHandler<CheckoutBasketCommand, CheckoutBasketResult>
    {
        public async Task<CheckoutBasketResult> Handle(
            CheckoutBasketCommand command,
            CancellationToken cancellationToken)
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var basket = await dbContext.shoppingCarts
                    .Include(cart => cart.Items)
                    .SingleOrDefaultAsync(
                        cart => cart.UserName == command.BasketCheckout.UserName,
                        cancellationToken);

                if (basket is null)
                {
                    throw new BasketNotFoundException(command.BasketCheckout.UserName);
                }

                var eventMessage = command.BasketCheckout.Adapt<BasketCheckoutEvent>();
                eventMessage.TotalPrice = basket.TotalPrice;
                eventMessage.Items = basket.Items
                    .Select(item => new BasketCheckoutItem(item.ProductId, item.Quantity, item.Price))
                    .ToList();

                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = typeof(BasketCheckoutEvent).AssemblyQualifiedName!,
                    Content = JsonSerializer.Serialize(eventMessage),
                    OccuredOn = DateTime.UtcNow
                };

                dbContext.outboxMessages.Add(outboxMessage);

                dbContext.shoppingCarts.Remove(basket);
                await dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new CheckoutBasketResult(true);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);

                return new CheckoutBasketResult(false);
            }
        }
    }
}
