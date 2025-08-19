using FoodOrderingSystem.Models;
using System.Text.Json.Serialization;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int FoodItemId { get; set; }
    public int Quantity { get; set; }

    [JsonIgnore] // Ignore during serialization/deserialization
    public virtual Order Order { get; set; }

    [JsonIgnore]
    public virtual FoodItem FoodItem { get; set; }
}
