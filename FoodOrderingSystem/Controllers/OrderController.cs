// Controllers/OrdersController.cs
using FoodOrderingSystem.DTOs;
using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Customer-only: Place an order
    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<ActionResult<Order>> PostOrder(OrderCreateDto dto)
    {
        if (dto.OrderItems == null || !dto.OrderItems.Any())
            return BadRequest("Order must have at least one item.");

        // Calculate total
        decimal total = 0;
        foreach (var itemDto in dto.OrderItems)
        {
            var food = await _context.FoodItems.FindAsync(itemDto.FoodItemId);
            if (food == null)
                return BadRequest($"FoodItemId {itemDto.FoodItemId} not found");
            total += food.Price * itemDto.Quantity;
        }

        // Discount
        decimal discount = total > 500 ? 50 : 0;
        decimal finalAmount = total - discount;

        // Random delivery agent
        var deliveryAgents = await _context.DeliveryAgents.ToListAsync();
        if (!deliveryAgents.Any())
            return BadRequest("No delivery agents available.");

        var random = new Random();
        var assignedAgent = deliveryAgents[random.Next(deliveryAgents.Count)];

        // Create order
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            PaymentMethod = dto.PaymentMethod,
            Status = dto.Status,
            TotalAmount = total,
            Discount = discount,
            FinalAmount = finalAmount,
            DeliveryAgentId = assignedAgent.Id,
            OrderItems = dto.OrderItems.Select(i => new OrderItem
            {
                FoodItemId = i.FoodItemId,
                Quantity = i.Quantity
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Load navigation properties for response
        await _context.Entry(order).Collection(o => o.OrderItems).LoadAsync();
        await _context.Entry(order).Reference(o => o.DeliveryAgent).LoadAsync();

        return CreatedAtAction(nameof(GetOrders), new { id = order.Id }, order);
    }

    // GET is accessible to Admin and Customer
    [Authorize(Roles = "Admin,Customer")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.FoodItem)
            .Include(o => o.DeliveryAgent)
            .ToListAsync();
    }

    // Admin-only: Update order
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrder(int id, Order order)
    {
        if (id != order.Id) return BadRequest();
        _context.Entry(order).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Admin-only: Delete order
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
