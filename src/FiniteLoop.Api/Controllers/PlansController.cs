using FiniteLoop.Core.Interfaces;
using FiniteLoop.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FiniteLoop.Api.Controllers;

/// <summary>Plans API: list and get by id.</summary>
[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Plan>> GetAll()
    {
        return Ok(_planService.GetAllPlans());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Plan> GetById(Guid id)
    {
        var plan = _planService.GetPlanById(id);
        if (plan == null)
            return NotFound();
        return Ok(plan);
    }
}
