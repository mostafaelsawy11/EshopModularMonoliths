using Basket.Basket.Dtos;
using Carter;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Basket.Basket.Features.AddItemIntoBasket
{
    public record AddItemIntoBasketRequest(string userName,ShoppingCartItemDto ShoppingCartItem);
    public record AddItemIntoBasketResponse(Guid Id);

    public class AddItemIntoBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/basket/{userName}/items", async ([FromRoute]string userName,[FromBody] AddItemIntoBasketRequest request, ISender sender) =>
            {
                var command = new AddItemInotBasketCommand(userName, request.ShoppingCartItem);
                var result = await sender.Send(command);
                var response = result.Adapt<AddItemIntoBasketResponse>();
                return Results.Created($"/basket/{userName}", response);
            })
            .WithName("AddItemIntoBasket")
            .Produces<AddItemIntoBasketResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Add an item to a basket")
            .WithDescription("Adds an item to the basket for the specified user.")
            .RequireAuthorization();

        }
    }
}
