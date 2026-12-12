
using Basket.Basket.Exceptions;
using Basket.Data;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System.Windows.Input;

namespace Basket.Basket.Features.DeleteBasket
{
    public record DeleteBasketCommand(string UserName)
        : ICommand<DeleteBasketResult>;
    public record DeleteBasketResult(bool IsSuccess);
    internal class DeleteBasketHandler(BasketDbContext dbContext)
        : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
        {
            var basket = await dbContext.shoppingCarts.SingleOrDefaultAsync(x => x.UserName == command.UserName, cancellationToken);
            if(basket is null)
            {
                throw new BasketNotFoundException(command.UserName);
            }
            dbContext.shoppingCarts.Remove(basket);
            await dbContext.SaveChangesAsync(cancellationToken);
            return new DeleteBasketResult(true);
        }
    }
}
