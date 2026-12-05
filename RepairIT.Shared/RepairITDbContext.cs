using Microsoft.EntityFrameworkCore;
namespace RepairIT.Shared;

public class RepairITDbContext : DbContext
{
    public DbSet<Computer> Computers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }

    public RepairITDbContext(DbContextOptions<RepairITDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=repairitinfo.db");
        }
    }
}

// note to self : use the following command when updating dbcontext
// dotnet ef migrations add InitialCreate     --project RepairIT.Shared     --startup-project RepairIT.CustomerService     --context RepairITDbContext