using Microsoft.AspNetCore.Mvc;
using RepairIT.Shared;

namespace RepairIT.RepairService;

[ApiController]
[Route("api/reparations")]
public class ReparationController : ControllerBase
{
    private readonly IReparationService _reparationService;
    private readonly ILogger<ReparationController> _logger;

    public ReparationController(IReparationService reparationService, ILogger<ReparationController> logger)
    {
        _reparationService = reparationService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAllReparations([FromQuery] bool includeArchived = false)
    {
        List<Reparation> reparations = _reparationService.ListReparations(includeArchived);
        _logger.LogInformation("Listing {Count} reparation(s)", reparations.Count);
        return Ok(reparations);
    }

    [HttpGet("{id}")]
    public IActionResult GetReparationById(int id)
    {
        Reparation? reparation = _reparationService.FindReparationById(id);
        return reparation == null ? NotFound() : Ok(reparation);
    }

    [HttpPost]
    public IActionResult EnregistrerReparation(TypeDeReparation type, decimal montant, int clientId, int ordinateurId, int utilisateurId)
    {
        Reparation newReparation = _reparationService.EnregistrerReparation(type, montant, clientId, ordinateurId, utilisateurId);
        _logger.LogInformation("Reparation #{ReparationId} enregistree", newReparation.Id);

        var location = Url.Action(nameof(GetReparationById), new { id = newReparation.Id }) ?? $"/{newReparation.Id}";
        return Created(location, newReparation);
    }

    [HttpPut("{id}/statut")]
    public IActionResult ChangerStatut(int id, StatutReparation statut)
    {
        Reparation? reparation = _reparationService.ChangerStatutReparation(id, statut);
        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} passee au statut {Statut}", reparation.Id, reparation.Statut);
        return NoContent();
    }

    [HttpPut("{id}/cloturer")]
    public IActionResult Cloturer(int id, StatutReparation statutFinal)
    {
        Reparation? reparation;
        try
        {
            reparation = _reparationService.CloturerReparation(id, statutFinal);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} cloturee avec le statut {Statut}", reparation.Id, reparation.Statut);
        return NoContent();
    }

    [HttpPut("{id}/archiver")]
    public IActionResult Archiver(int id)
    {
        Reparation? reparation = _reparationService.ArchiverReparation(id);
        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} archivee", reparation.Id);
        return NoContent();
    }
}
