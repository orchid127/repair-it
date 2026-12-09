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
    public IActionResult SaveReparation(RepairType type, decimal price, int customerId, int computerId, int userId)
    {
        Reparation newReparation = _reparationService.SaveReparation(type, price, customerId, computerId, userId);
        _logger.LogInformation("Reparation #{ReparationId} saved", newReparation.Id);

        var location = Url.Action(nameof(GetReparationById), new { id = newReparation.Id }) ?? $"/{newReparation.Id}";
        return Created(location, newReparation);
    }

    [HttpPut("{id}/status")]
    public IActionResult ChangeStatus(int id, RepairStatus status)
    {
        Reparation? reparation = _reparationService.ChangeReparationStatus(id, status);
        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} has now the status {Statut}", reparation.Id, reparation.Status);
        return NoContent();
    }

    [HttpPut("{id}/completed")]
    public IActionResult CompleteReparation(int id, RepairStatus finalStatus)
    {
        Reparation? reparation;
        try
        {
            reparation = _reparationService.CompleteReparation(id, finalStatus);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} completed with status {Statut}", reparation.Id, reparation.Status);
        return NoContent();
    }

    [HttpPut("{id}/archived")]
    public IActionResult Archive(int id)
    {
        Reparation? reparation = _reparationService.ArchiveReparation(id);
        if (reparation == null)
        {
            return NotFound();
        }

        _logger.LogInformation("Reparation #{ReparationId} archived", reparation.Id);
        return NoContent();
    }
}
