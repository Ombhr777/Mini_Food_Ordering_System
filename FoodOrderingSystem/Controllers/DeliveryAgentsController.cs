using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class DeliveryAgentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DeliveryAgentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/DeliveryAgents
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeliveryAgent>>> GetDeliveryAgents()
    {
        return await _context.DeliveryAgents.ToListAsync();
    }

    // POST: api/DeliveryAgents
    [HttpPost]
    public async Task<ActionResult<DeliveryAgent>> PostDeliveryAgent(DeliveryAgent agent)
    {
        _context.DeliveryAgents.Add(agent);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDeliveryAgents), new { id = agent.Id }, agent);
    }

    // PUT: api/DeliveryAgents/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDeliveryAgent(int id, DeliveryAgent agent)
    {
        if (id != agent.Id)
            return BadRequest();

        _context.Entry(agent).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/DeliveryAgents/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDeliveryAgent(int id)
    {
        var agent = await _context.DeliveryAgents.FindAsync(id);
        if (agent == null)
            return NotFound();

        _context.DeliveryAgents.Remove(agent);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
