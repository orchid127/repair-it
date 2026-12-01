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
            .HasOne(r => r.Ordinateur)
            .WithMany()
            .HasForeignKey(r => r.OrdinateurId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reparation>()
            .HasOne(r => r.Utilisateur)
            .WithMany()
            .HasForeignKey(r => r.UtilisateurId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reparation>()
            .HasOne(r => r.Client)
            .WithMany()
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
