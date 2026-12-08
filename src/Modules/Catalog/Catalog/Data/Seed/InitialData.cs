using Shared.Data.Seed;

namespace Catalog.Data.Seed
{
    public static class InitialData
    {
        public static  IEnumerable<Product> Products => new List<Product>
        {
             Product.Create(
        Guid.NewGuid(),
        "Laptop",
        new List<string> { "Electronics", "Computers" },
        "High-performance laptop for work and gaming",
        "laptop.jpg",
        1299.99m
    ),

    Product.Create(
        Guid.NewGuid(),
        "Wireless Mouse",
        new List<string> { "Electronics", "Accessories" },
        "Ergonomic wireless mouse with adjustable DPI",
        "mouse.jpg",
        29.99m
    ),

    Product.Create(
        Guid.NewGuid(),
        "Mechanical Keyboard",
        new List<string> { "Electronics", "Accessories" },
        "Mechanical keyboard with RGB lighting",
        "keyboard.jpg",
        89.99m
    ),

    Product.Create(
        Guid.NewGuid(),
        "Smartphone",
        new List<string> { "Electronics", "Mobile" },
        "Latest smartphone with high-resolution camera",
        "smartphone.jpg",
        799.99m
    ),

    Product.Create(
        Guid.NewGuid(),
        "Headphones",
        new List<string> { "Electronics", "Audio" },
        "Wireless noise-cancelling headphones",
        "headphones.jpg",
        149.99m
    )
            // Add more products as needed
        };
    }
}
