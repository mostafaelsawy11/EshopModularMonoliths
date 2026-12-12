
using Basket.Basket.Dtos;
using Basket.Basket.Models;
using Basket.Data;
using FluentValidation;
using Shared.CQRS;

namespace Basket.Basket.Features.CreateBasket
{
    public record CreateBasketCommand(ShoppingCartDto ShoppingCart) : ICommand<CreateBasketRseult>;
    public record CreateBasketRseult(Guid Id);
    

    public class CreateBasketCommandValidator : AbstractValidator<CreateBasketCommand>
    {
        public CreateBasketCommandValidator()
        {
            RuleFor(x => x.ShoppingCart.UserName).NotEmpty().WithMessage("UserName Is Required");
        }
    }
    internal class CreateBasketHandler(BasketDbContext dbContext)
        : ICommandHandler<CreateBasketCommand, CreateBasketRseult>
    {
        public async Task<CreateBasketRseult> Handle(CreateBasketCommand command, CancellationToken cancellationToken)
        {
            var shoppingCart = CreateNewBasket(command.ShoppingCart);
            dbContext.shoppingCarts.Add(shoppingCart);
            await dbContext.SaveChangesAsync(cancellationToken);
            return new CreateBasketRseult(shoppingCart.Id);
        }

        private ShoppingCart CreateNewBasket(ShoppingCartDto shoppingCartDto)
        {
            var newBasket = ShoppingCart.Create(
                    Guid.NewGuid(),
                    shoppingCartDto.UserName
                );
            shoppingCartDto.Items.ForEach(item =>
            {
                 newBasket.AddItem(
                    item.ProductId,
                    item.Quantity,
                    item.Color,
                    item.Price,
                    item.ProductName

                    );
            });
            return newBasket;
        }
    }
}
