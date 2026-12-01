using RepairIT.Shared;

namespace RepairIT.RepairService;

public interface IReparationService
{
    public Reparation EnregistrerReparation(TypeDeReparation type, decimal montant, int clientId, int ordinateurId, int utilisateurId);
    public List<Reparation> ListReparations(bool includeArchived = false);
    public Reparation? FindReparationById(int id);
    public Reparation? ChangerStatutReparation(int id, StatutReparation statut);
    public Reparation? CloturerReparation(int id, StatutReparation statutFinal);
    public Reparation? ArchiverReparation(int id);
}
