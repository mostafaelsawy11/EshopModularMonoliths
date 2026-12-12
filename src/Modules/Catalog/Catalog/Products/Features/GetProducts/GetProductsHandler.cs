
using Catalog.Data;
using Catalog.Products.Dtos;
using Mapster;
using Shared.CQRS;
using Shared.Pagination;

namespace Catalog.Products.Features.GetProducts
{
    public record GetProductsQuery(PaginationRequest PaginationRequest)
        : IQuery<GetProductResult>;
    public record GetProductResult(PaginatedResult<ProductDto> Products);

    internal class GetProductsHandler(CatalogDbContext dbContext)
        : IQueryHandler<GetProductsQuery, GetProductResult>
    {
        public async Task<GetProductResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            var pageIndex = query.PaginationRequest.PageIndex;
            var pageSize = query.PaginationRequest.PageSize;
            var totalcount = await dbContext.Products.LongCountAsync(cancellationToken);

            var products = await dbContext.Products.AsNoTracking()
                .OrderBy(p => p.Name)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            var productsDtos = products.Adapt<List<ProductDto>>();
            return new GetProductResult(
                new PaginatedResult<ProductDto>(
                    pageIndex,
                    pageSize,
                    totalcount,
                    productsDtos)
                );
        }

       
    }
}
