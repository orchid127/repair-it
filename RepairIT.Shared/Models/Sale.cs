namespace RepairIT.Shared;

public class Sale
{
    public int Id { get; init; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public int CustomerId { get; set; }
    public int UserId { get; set; }
    public int ComputerId { get; set; }
    public Customer? Customer { get; set; }
    public User? User { get; set; }
    public Computer? Computer { get; set; }
}
