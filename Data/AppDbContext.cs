namespace Probando_Api_Rest.Data
{
    using Microsoft.EntityFrameworkCore;
    using Probando_Api_Rest.Models;

    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "server=.;database=Mitienda5;Trusted_Connection=true");
        }

        public DbSet<Producto> Producto { get; set; }
    }
}
