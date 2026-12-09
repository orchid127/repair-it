using Microsoft.EntityFrameworkCore;
using RepairIT.Shared;
namespace RepairIT.CatalogService;

public class RepairITDbContext(DbContextOptions<RepairITDbContext> options) : DbContext(options)
{
    public DbSet<Computer> Computers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Reparation> Reparations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reparation>()
            .HasOne(r => r.Computer)
            .WithMany()
            .HasForeignKey(r => r.ComputerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reparation>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reparation>()
            .HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
