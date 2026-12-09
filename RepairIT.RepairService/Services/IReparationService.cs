using RepairIT.Shared;

namespace RepairIT.RepairService;

public interface IReparationService
{
    public Reparation SaveReparation(RepairType type, decimal price, int customerId, int computerId, int userId);
    public List<Reparation> ListReparations(bool includeArchived = false);
    public Reparation? FindReparationById(int id);
    public Reparation? ChangeReparationStatus(int id, RepairStatus status);
    public Reparation? CompleteReparation(int id, RepairStatus finalStatus);
    public Reparation? ArchiveReparation(int id);
}
