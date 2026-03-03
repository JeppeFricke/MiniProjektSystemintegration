using Airport.Data;
using Airport.Messaging;
using Airport.Models;
using Airport.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airport.Controllers;

[ApiController]
[Route("[controller]")]
public class FlightController : ControllerBase
{
    
    private readonly IRabbitPublisher _publisher;
    private readonly FlightContext  _context;
    
    public FlightController(FlightContext context, IRabbitPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Flyafgang>>> GetFlyafgange()
    {
        return await _context.Flyafgange.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Flyafgang>> PostFlyafgang([FromBody] Flyafgang flyafgang)
    {
        _context.Flyafgange.Add(flyafgang);
        await _context.SaveChangesAsync();
        
        await  _publisher.PublishAsync(new FlyafgangEvent("Created", flyafgang, DateTime.UtcNow));
        
        
        return CreatedAtAction(nameof(GetFlyafgange), new { id = flyafgang.Id }, flyafgang);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutFlyafgang(long id, Flyafgang flyafgang)
    {
        if (id != flyafgang.Id)
        {
            return BadRequest();
        }

        _context.Entry(flyafgang).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Flyafgange.Any(f => f.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        
        await _publisher.PublishAsync(new FlyafgangEvent("Updated", flyafgang, DateTime.UtcNow));
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFlyafgang(long id)
    {
        var flyafgang = await _context.Flyafgange.FindAsync(id);
        if (flyafgang == null)
        {
            return NotFound();
        }

        _context.Flyafgange.Remove(flyafgang);
        await _context.SaveChangesAsync();
        
        await _publisher.PublishAsync(new FlyafgangEvent("Deleted", flyafgang, DateTime.UtcNow));
        
        return NoContent();
    }
    
    
}