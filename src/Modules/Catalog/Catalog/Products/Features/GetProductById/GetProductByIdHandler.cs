
using Catalog.Data;
using Catalog.Products.Dtos;
using Mapster;
using Shared.CQRS;

namespace Catalog.Products.Features.GetProductById
{
    public record GetProductByIdQuery(Guid Id)
        : IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(ProductDto Product);
    internal class GetProductByIdHandler(CatalogDbContext dbContext)
        : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == query.Id, cancellationToken);
            if (product == null)
            {
                throw new Exception($"Product with id {query.Id} not found");
            }
            var productDto = product.Adapt<ProductDto>();
            return new GetProductByIdResult(productDto);
        }
    
    }
}
