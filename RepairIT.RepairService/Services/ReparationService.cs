using RepairIT.CatalogService;
using RepairIT.Shared;

namespace RepairIT.RepairService;

public class ReparationService : IReparationService
{
    private static readonly RepairStatus[] StatutsDeCloture =
    [
        RepairStatus.Completed,
        RepairStatus.Delivered,
        RepairStatus.Cancelled
    ];

    private readonly RepairITDbContext _context;

    public ReparationService(RepairITDbContext context)
    {
        _context = context;
    }

    public Reparation SaveReparation(RepairType type, decimal price, int customerId, int computerId, int userId)
    {
        Reparation newReparation = new Reparation
        {
            Type = type,
            Price = price,
            CustomerId = customerId,
            ComputerId = computerId,
            UserId = userId
        };

        _context.Reparations.Add(newReparation);
        _context.SaveChanges();
        return newReparation;
    }

    public List<Reparation> ListReparations(bool includeArchived = false)
    {
        return includeArchived
            ? _context.Reparations.ToList()
            : _context.Reparations.Where(r => !r.IsArchived).ToList();
    }

    public Reparation? FindReparationById(int id)
    {
        return _context.Reparations.Find(id);
    }

    public Reparation? ChangeReparationStatus(int id, RepairStatus status)
    {
        Reparation? reparation = FindReparationById(id);

        if (reparation != null)
        {
            reparation.Status = status;
            _context.SaveChanges();
        }

        return reparation;
    }

    public Reparation? CompleteReparation(int id, RepairStatus finalStatus)
    {
        if (!StatutsDeCloture.Contains(finalStatus))
        {
            throw new ArgumentException($"'{finalStatus}' n'est pas un statut de clôture valide.", nameof(finalStatus));
        }

        Reparation? reparation = FindReparationById(id);

        if (reparation != null)
        {
            reparation.Status = finalStatus;
            reparation.CompletionDate = DateTime.UtcNow;
            _context.SaveChanges();
        }

        return reparation;
    }

    public Reparation? ArchiveReparation(int id)
    {
        Reparation? reparation = FindReparationById(id);

        if (reparation != null)
        {
            reparation.IsArchived = true;
            _context.SaveChanges();
        }

        return reparation;
    }
}
