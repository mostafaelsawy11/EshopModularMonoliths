using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Shared.DDD;
using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Basket.Models
{
    public class ShoppingCart : Aggregate<Guid>
    {
        public string UserName { get; private set; } = default!;
        private readonly List<ShoppingCartItem> _items = new();
        public IReadOnlyList<ShoppingCartItem> Items => _items.AsReadOnly();
        public decimal TotalPrice => Items.Sum(x => x.Price * x.Quantity);
        public static ShoppingCart Create(Guid id , string userName)
        {
            ArgumentException.ThrowIfNullOrEmpty(userName);
            var shoppingCart = new ShoppingCart
            {
                Id = id,
                UserName = userName


            };
            return shoppingCart;
        }
        public void AddItem(Guid productId ,int quantity , string color , decimal price , string productName)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
            var exist = Items.FirstOrDefault(x => x.ProductId == productId);
            if(exist != null)
            {
                exist.Quantity += quantity;
            }
            else
            {
                var newItem = new ShoppingCartItem(Id, productId, quantity, color, price, productName);
                _items.Add(newItem);
            }
        }
        public void RemoveItem(Guid productId)
        {
            var exist = Items.FirstOrDefault(x => x.ProductId == productId);
            if (exist != null)
            {
                _items.Remove(exist);
            }
        }
    }
}
