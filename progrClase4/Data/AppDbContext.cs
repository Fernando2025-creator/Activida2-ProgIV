using Microsoft.EntityFrameworkCore;
using progrClase4.Models;

namespace progrClase4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Persona> Personas => Set<Persona>();
    }

}
