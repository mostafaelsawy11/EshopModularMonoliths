using Basket.Basket.Models;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Basket.Data.JsonConverters
{
    public class ShoppingCartConverter : JsonConverter<ShoppingCart>
    {
        public override ShoppingCart Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var jsonDocument = JsonDocument.ParseValue(ref reader);
            var rootElement = jsonDocument.RootElement;

            var id = rootElement.GetProperty("id").GetGuid();
            var userName = rootElement.GetProperty("userName").GetString()
                ?? throw new JsonException("ShoppingCart.userName cannot be null.");
            var itemsElement = rootElement.GetProperty("items");

            var shoppingCart = ShoppingCart.Create(id, userName);
            var items = itemsElement.Deserialize<List<ShoppingCartItem>>(options);
            if (items is not null)
            {
                var itemsField = typeof(ShoppingCart).GetField(
                    "_items",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (itemsField is null)
                {
                    throw new InvalidOperationException("ShoppingCart._items field was not found.");
                }

                itemsField.SetValue(shoppingCart, items);
            }

            return shoppingCart;
        }

        public override void Write(Utf8JsonWriter writer, ShoppingCart value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("id", value.Id);
            writer.WriteString("userName", value.UserName);
            writer.WritePropertyName("items");
            JsonSerializer.Serialize(writer, value.Items, options);
            writer.WriteEndObject();
        }
    }
}
