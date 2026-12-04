
using Microsoft.EntityFrameworkCore;
using SistemaProdutos.API.Models;

namespace SistemaProdutos.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Produto> Produto { get; set; }
    }
}