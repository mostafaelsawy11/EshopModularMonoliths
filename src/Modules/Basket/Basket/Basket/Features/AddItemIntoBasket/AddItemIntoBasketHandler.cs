
using Basket.Basket.Dtos;

using Basket.Data.Repository;
using Catalog.Contracts.Products.Features.GetProductById;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;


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
    internal class AddItemIntoBasketHandler(IBasketRepository repository,ISender sender)
        : ICommandHandler<AddItemInotBasketCommand, AddItemIntoBasketResult>
    {
        public async Task<AddItemIntoBasketResult> Handle(AddItemInotBasketCommand command, CancellationToken cancellationToken)
        {

            var shoppingCart = await repository.GetBasket(command.UserName, true, cancellationToken);
            var result = await sender.Send(new GetProductByIdQuery(command.ShoppingCartItem.ProductId));
            shoppingCart.AddItem(
                command.ShoppingCartItem.ProductId,
                command.ShoppingCartItem.Quantity,
                command.ShoppingCartItem.Color,
                result.Product.Price,
                result.Product.Name
                );
            await repository.SaveChangesAsync(command.UserName,cancellationToken);
            return new  AddItemIntoBasketResult(shoppingCart.Id);
        }
    }
}
