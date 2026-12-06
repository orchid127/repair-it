using RepairIT.CatalogService;
using RepairIT.Shared;

namespace RepairIT.RepairService;

public class ReparationService : IReparationService
{
    private static readonly StatutReparation[] StatutsDeCloture =
    [
        StatutReparation.Termine,
        StatutReparation.Livre,
        StatutReparation.Annule
    ];

    private readonly RepairITDbContext _context;

    public ReparationService(RepairITDbContext context)
    {
        _context = context;
    }

    public Reparation EnregistrerReparation(TypeDeReparation type, decimal montant, int clientId, int ordinateurId, int utilisateurId)
    {
        Reparation newReparation = new Reparation
        {
            Type = type,
            Montant = montant,
            ClientId = clientId,
            OrdinateurId = ordinateurId,
            UtilisateurId = utilisateurId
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

    public Reparation? ChangerStatutReparation(int id, StatutReparation statut)
    {
        Reparation? reparation = FindReparationById(id);

        if (reparation != null)
        {
            reparation.Statut = statut;
            _context.SaveChanges();
        }

        return reparation;
    }

    public Reparation? CloturerReparation(int id, StatutReparation statutFinal)
    {
        if (!StatutsDeCloture.Contains(statutFinal))
        {
            throw new ArgumentException($"'{statutFinal}' n'est pas un statut de clôture valide.", nameof(statutFinal));
        }

        Reparation? reparation = FindReparationById(id);

        if (reparation != null)
        {
            reparation.Statut = statutFinal;
            reparation.DateCloture = DateTime.UtcNow;
            _context.SaveChanges();
        }

        return reparation;
    }

    public Reparation? ArchiverReparation(int id)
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
