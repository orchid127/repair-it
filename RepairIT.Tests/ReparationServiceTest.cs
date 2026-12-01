using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService;
using RepairIT.RepairService;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class ReparationServiceTest
{
    private RepairITDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<RepairITDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new RepairITDbContext(options);
    }

    [Fact]
    public void EnregistrerReparation_ReturnsNewReparationEnAttente()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);

        // Act
        Reparation newReparation = service.EnregistrerReparation(TypeDeReparation.Diagnostic, 49.90m, clientId: 1, ordinateurId: 1, utilisateurId: 1);

        // Assert
        Assert.NotNull(newReparation);
        Assert.Equal(StatutReparation.EnAttente, newReparation.Statut);
        Assert.Contains(context.Reparations, r => r.Id == newReparation.Id);
    }

    [Fact]
    public void ListReparations_ExcludesArchivedByDefault()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);
        Reparation reparation = service.EnregistrerReparation(TypeDeReparation.ChangementSSD, 120m, 1, 1, 1);
        service.ArchiverReparation(reparation.Id);

        // Act
        List<Reparation> reparations = service.ListReparations();

        // Assert
        Assert.DoesNotContain(reparations, r => r.Id == reparation.Id);
    }

    [Fact]
    public void CloturerReparation_SetsStatutAndDateCloture()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);
        Reparation reparation = service.EnregistrerReparation(TypeDeReparation.NettoyageComplet, 30m, 1, 1, 1);

        // Act
        Reparation? cloturee = service.CloturerReparation(reparation.Id, StatutReparation.Livre);

        // Assert
        Assert.NotNull(cloturee);
        Assert.Equal(StatutReparation.Livre, cloturee!.Statut);
        Assert.NotNull(cloturee.DateCloture);
    }

    [Fact]
    public void CloturerReparation_RejectsNonFinalStatut()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);
        Reparation reparation = service.EnregistrerReparation(TypeDeReparation.Diagnostic, 10m, 1, 1, 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.CloturerReparation(reparation.Id, StatutReparation.EnCours));
    }

    [Fact]
    public void ArchiverReparation_CantArchiveInexistingReparation()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);

        // Act
        Reparation? archivee = service.ArchiverReparation(1);

        // Assert
        Assert.Null(archivee);
    }
}
