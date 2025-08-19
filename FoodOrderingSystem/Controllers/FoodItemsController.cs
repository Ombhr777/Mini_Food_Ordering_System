// Controllers/FoodItemsController.cs
using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class FoodItemsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public FoodItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Admin-only: Add new food item
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<FoodItem>> PostFoodItem(FoodItem foodItem)
    {
        _context.FoodItems.Add(foodItem);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetFoodItems), new { id = foodItem.Id }, foodItem);
    }

    // GET is accessible to everyone
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItem>>> GetFoodItems()
    {
        return await _context.FoodItems.ToListAsync();
    }

    // Admin-only: Update food item
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFoodItem(int id, FoodItem foodItem)
    {
        if (id != foodItem.Id) return BadRequest();
        _context.Entry(foodItem).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Admin-only: Delete food item
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFoodItem(int id)
    {
        var foodItem = await _context.FoodItems.FindAsync(id);
        if (foodItem == null) return NotFound();
        _context.FoodItems.Remove(foodItem);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
