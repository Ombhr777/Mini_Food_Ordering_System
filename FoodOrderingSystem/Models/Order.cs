using FoodOrderingSystem.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
    public string PaymentMethod { get; set; }
    public int DeliveryAgentId { get; set; }
    public string Status { get; set; }

    // Navigation property for OrderItems
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Navigation property for DeliveryAgent
    public virtual DeliveryAgent DeliveryAgent { get; set; }
}
