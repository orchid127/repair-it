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
        Reparation newReparation = service.SaveReparation(RepairType.Diagnostic, 49.90m, customerId: 1, computerId: 1, userId: 1);

        // Assert
        Assert.NotNull(newReparation);
        Assert.Equal(RepairStatus.Pending, newReparation.Status);
        Assert.Contains(context.Reparations, r => r.Id == newReparation.Id);
    }

    [Fact]
    public void ListReparations_ExcludesArchivedByDefault()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);
        Reparation reparation = service.SaveReparation(RepairType.SSDReplacement, 120m, 1, 1, 1);
        service.ArchiveReparation(reparation.Id);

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
        Reparation reparation = service.SaveReparation(RepairType.FullCleaning, 30m, 1, 1, 1);

        // Act
        Reparation? completedReparation = service.CompleteReparation(reparation.Id, RepairStatus.Delivered);

        // Assert
        Assert.NotNull(completedReparation);
        Assert.Equal(RepairStatus.Delivered, completedReparation!.Status);
        Assert.NotNull(completedReparation.CompletionDate);
    }

    [Fact]
    public void CloturerReparation_RejectsNonFinalStatut()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);
        Reparation reparation = service.SaveReparation(RepairType.Diagnostic, 10m, 1, 1, 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.CompleteReparation(reparation.Id, RepairStatus.InProgress));
    }

    [Fact]
    public void ArchiverReparation_CantArchiveInexistingReparation()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        ReparationService service = new ReparationService(context);

        // Act
        Reparation? archived = service.ArchiveReparation(1);

        // Assert
        Assert.Null(archived);
    }
}
