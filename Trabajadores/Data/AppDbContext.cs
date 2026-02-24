using Microsoft.EntityFrameworkCore;
using Trabajadores.Models;

namespace Trabajadores.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<Trabajador> Trabajadores { get; set; }
    }
}
