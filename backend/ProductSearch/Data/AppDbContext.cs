using Microsoft.EntityFrameworkCore;
using ProductSearch.Models;

namespace ProductSearch.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Indexes for common searchable fields
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Category);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Brand);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU);
        }
    }
}
