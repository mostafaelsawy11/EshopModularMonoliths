using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Orders.Models;

namespace Ordering.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(order => order.Id);

            builder.Property(order => order.CustomerId).IsRequired();
            builder.Property(order => order.OrderName)
                .HasMaxLength(50)
                .IsRequired();

            builder.ComplexProperty(order => order.ShippingAddress, addressBuilder =>
            {
                addressBuilder.Property(address => address.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.LastName)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.EmailAddress)
                    .HasMaxLength(50);
                addressBuilder.Property(address => address.AddressLine)
                    .HasMaxLength(180)
                    .IsRequired();
                addressBuilder.Property(address => address.Country)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.State)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.ZipCode)
                    .HasMaxLength(10)
                    .IsRequired();
            });

            builder.ComplexProperty(order => order.BillingAddress, addressBuilder =>
            {
                addressBuilder.Property(address => address.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.LastName)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.EmailAddress)
                    .HasMaxLength(50);
                addressBuilder.Property(address => address.AddressLine)
                    .HasMaxLength(180)
                    .IsRequired();
                addressBuilder.Property(address => address.Country)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.State)
                    .HasMaxLength(50)
                    .IsRequired();
                addressBuilder.Property(address => address.ZipCode)
                    .HasMaxLength(10)
                    .IsRequired();
            });

            builder.ComplexProperty(order => order.Payment, paymentBuilder =>
            {
                paymentBuilder.Property(payment => payment.CardName)
                    .HasMaxLength(50);
                paymentBuilder.Property(payment => payment.CardNumber)
                    .HasMaxLength(24)
                    .IsRequired();
                paymentBuilder.Property(payment => payment.Expiration)
                    .HasMaxLength(10)
                    .IsRequired();
                paymentBuilder.Property(payment => payment.CVV)
                    .HasMaxLength(3)
                    .IsRequired();
                paymentBuilder.Property(payment => payment.PaymentMethod)
                    .IsRequired();
            });

            builder.HasMany(order => order.Items)
                .WithOne()
                .HasForeignKey(item => item.OrderId);

            builder.Navigation(order => order.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
