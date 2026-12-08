
using Catalog.Data;
using Catalog.Products.Dtos;
using Mapster;
using Shared.CQRS;

namespace Catalog.Products.Features.GetProducts
{
    public record GetProductsQuery()
        : IQuery<GetProductResult>;
    public record GetProductResult(IEnumerable<ProductDto> Products);

    internal class GetProductsHandler(CatalogDbContext dbContext)
        : IQueryHandler<GetProductsQuery, GetProductResult>
    {
        public async Task<GetProductResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            var products = await dbContext.Products.AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
            var productsDtos = products.Adapt<List<ProductDto>>();
            return new GetProductResult(productsDtos);
        }

       
    }
}
