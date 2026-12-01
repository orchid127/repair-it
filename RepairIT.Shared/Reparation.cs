namespace RepairIT.Shared;

public enum TypeDeReparation
{
    Diagnostic,
    ReinstallationWindows,
    NettoyageComplet,
    ChangementEcran,
    ChangementSSD,
    ChangementRAM,
    ChangementBatterie,
    SuppressionVirus,
    RecuperationDonnees
}

public enum StatutReparation
{
    EnAttente,
    Diagnostic,
    EnCours,
    Termine,
    Livre,
    Annule
}

public class Reparation
{
    public int Id { get; init; }
    public DateTime DateDepot { get; set; } = DateTime.UtcNow;
    public DateTime? DateCloture { get; set; }
    public StatutReparation Statut { get; set; } = StatutReparation.EnAttente;
    public TypeDeReparation Type { get; set; }
    public decimal Montant { get; set; }
    public bool IsArchived { get; set; } = false;

    public int ClientId { get; set; }
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }

    public Computer? Ordinateur { get; set; }
    public User? Utilisateur { get; set; }
    public Customer? Client { get; set; }
}
