namespace RepairIT.Shared;

public enum RepairType
{
    Diagnostic,
    WindowsReinstallation,
    FullCleaning,
    ScreenReplacement,
    SSDReplacement,
    RAMReplacement,
    BatteryReplacement,
    VirusRemoval,
    DataRecovery
}

public enum RepairStatus
{
    Pending,
    Diagnosing,
    InProgress,
    Completed,
    Delivered,
    Cancelled
}

public class Reparation
{
    public int Id { get; init; }
    public DateTime DropOffDate { get; set; } = DateTime.UtcNow;
    public DateTime? CompletionDate { get; set; }
    public RepairStatus Status { get; set; } = RepairStatus.Pending;
    public RepairType Type { get; set; }
    public decimal Price { get; set; }
    public bool IsArchived { get; set; } = false;
    public int CustomerId { get; set; }
    public int ComputerId { get; set; }
    public int UserId { get; set; }
    public Computer? Computer { get; set; }
    public User? User { get; set; }
    public Customer? Customer { get; set; }
}
