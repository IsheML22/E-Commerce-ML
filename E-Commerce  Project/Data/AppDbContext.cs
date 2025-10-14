using Microsoft.EntityFrameworkCore;
using E_Commerce_Project.Models;

namespace E_Commerce_Project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ✅ “required” evita el warning de posible valor nulo (CS8618)
        public required DbSet<Producto> Productos { get; set; }
    }
}
