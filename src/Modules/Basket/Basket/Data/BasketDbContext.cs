using Basket.Basket.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Basket.Data
{
    public class BasketDbContext : DbContext
    {
        public BasketDbContext(DbContextOptions<BasketDbContext> options):
            base(options)
        { }
        public DbSet<ShoppingCart> shoppingCarts => Set<ShoppingCart>();
        public DbSet<ShoppingCartItem> shoppingCartItems => Set<ShoppingCartItem>();
        public DbSet<OutboxMessage> outboxMessages => Set<OutboxMessage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.HasDefaultSchema("basket");
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }
    }
}
