
using Microsoft.EntityFrameworkCore;
using PerfintHealthcareApp.Models;

namespace PerfintHealthcareApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<PerfintHealthcareApp.Models.Component> Components
        { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Components)
                .WithOne(c => c.Product)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PerfintHealthcareApp.Models.Component>()
                .Property(c => c.UnitCost)
                .HasColumnType("decimal(18,2)");
        }
    }
}
