
using Catalog.Data;
using Catalog.Products.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.CQRS;
using System.Windows.Input;

namespace Catalog.Products.Features.CreateProduct
{
    public record CreateProductCommand(ProductDto Product)
        : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Product.Name).NotEmpty().WithMessage("Product name is required.");
            RuleFor(x => x.Product.Category).NotEmpty().WithMessage("Product category is required.");
            RuleFor(x => x.Product.Description).NotEmpty().WithMessage("Product description is required.");
            RuleFor(x => x.Product.Price).GreaterThan(0).WithMessage("Product price must be greater than zero.");
            RuleFor(x => x.Product.ImagFile).NotEmpty().WithMessage("Product image file is required.");
        }
    }   
    internal class CreateProductHandler(CatalogDbContext dbContext)
        : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {

            


            //busnes logic to create product
            var product = CreateNewProduct(command.Product);
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync(cancellationToken);
            return new CreateProductResult(product.Id);

        }
        private Product CreateNewProduct(ProductDto productDto)
        {
            var product = Product.Create(
                  Guid.NewGuid(),
                    productDto.Name,
                    productDto.Category,
                    productDto.Description,
                    productDto.ImagFile,
                    productDto.Price
                );
            return product;
        }
    

    }
}
