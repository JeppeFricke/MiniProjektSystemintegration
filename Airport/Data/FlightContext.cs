using Airport.Models;
using Microsoft.EntityFrameworkCore;

namespace Airport.Data;

public class FlightContext : DbContext
{
    public FlightContext(DbContextOptions<FlightContext> options) : base(options)
    {
        
    }

    public DbSet<Flyafgang> Flyafgange { get; set; } = null!;

}