
using Basket.Basket.Dtos;
using Basket.Basket.Exceptions;
using Basket.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System.Security.Cryptography.X509Certificates;

namespace Basket.Basket.Features.AddItemIntoBasket
{
    public record AddItemInotBasketCommand(string UserName, ShoppingCartItemDto ShoppingCartItem)
        : ICommand<AddItemIntoBasketResult>;
    public record AddItemIntoBasketResult(Guid Id);
    public class AddItemIntoBasketCommandValidator:AbstractValidator<AddItemInotBasketCommand>
    {
        public AddItemIntoBasketCommandValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required");
            RuleFor(x => x.ShoppingCartItem.ProductId).NotEmpty().WithMessage("ProductId is required");
            RuleFor(x => x.ShoppingCartItem.Quantity).GreaterThan(0).WithMessage("quanitity msut be greater than 0");


        }
    }
    internal class AddItemIntoBasketHandler(BasketDbContext dbContext)
        : ICommandHandler<AddItemInotBasketCommand, AddItemIntoBasketResult>
    {
        public async Task<AddItemIntoBasketResult> Handle(AddItemInotBasketCommand command, CancellationToken cancellationToken)
        {
            var shoppingCart = await dbContext.shoppingCarts
                .Include(x => x.Items)
                .SingleOrDefaultAsync(x => x.UserName == command.UserName, cancellationToken);
            if(shoppingCart is null)
            {
                throw new BasketNotFoundException(command.UserName);
            }
            shoppingCart.AddItem(
                command.ShoppingCartItem.ProductId,
                command.ShoppingCartItem.Quantity,
                command.ShoppingCartItem.Color,
                command.ShoppingCartItem.Price,
                command.ShoppingCartItem.ProductName
                );
            await dbContext.SaveChangesAsync(cancellationToken);
            return new  AddItemIntoBasketResult(shoppingCart.Id);
        }
    }
}
