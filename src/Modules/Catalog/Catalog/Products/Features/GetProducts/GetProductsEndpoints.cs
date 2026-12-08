using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Products.Features.GetProducts
{
    public record GetProductsResponse(IEnumerable<ProductDto> Products);
    public class GetProductsEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products", static async (ISender sender) =>
            {
                var query = new GetProductsQuery();
                var result = await sender.Send(query);
                var response = result.Adapt<GetProductsResponse>();
                return Results.Ok(response);
            }).WithName("GetProducts")
            .Produces<GetProductsResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Retrieve a list of products")
            .WithDescription("Fetches a list of all products in the catalog.");
        }
    }
}
