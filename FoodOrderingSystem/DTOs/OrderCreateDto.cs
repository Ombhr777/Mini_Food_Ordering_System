using System.Collections.Generic;

namespace FoodOrderingSystem.DTOs
{
    public class OrderCreateDto
    {
        public int CustomerId { get; set; }
        public string PaymentMethod { get; set; } // "Cash" or "UPI"
        public string Status { get; set; } = "Pending";
        public List<OrderItemDto> OrderItems { get; set; }
    }
}
