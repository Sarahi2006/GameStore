using Appweb2.Models;
using Microsoft.EntityFrameworkCore;

namespace Appweb2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) { }

        public DbSet<Usuario>Usuarios { get; set; }
        public DbSet<VideoJuegos>VideoJuegos { get; set; }

        public DbSet<Compra>Compra { get; set; }

        
    }
}
