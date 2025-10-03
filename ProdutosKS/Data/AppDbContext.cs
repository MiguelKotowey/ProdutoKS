using Microsoft.EntityFrameworkCore;
using ProdutosKS.Models;

namespace ProdutosKS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>().HasIndex(p => p.Nome).IsUnique();
        }
    }
}
