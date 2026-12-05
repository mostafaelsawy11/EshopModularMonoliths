


namespace Catalog.Products.Events
{
    public record ProductChangedPriceEvent(Product Product) : IDomainEvent;
}
