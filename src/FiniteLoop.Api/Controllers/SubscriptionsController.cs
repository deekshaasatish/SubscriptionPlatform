using FiniteLoop.Core.Interfaces;
using FiniteLoop.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FiniteLoop.Api.Controllers;

/// <summary>Subscriptions API: list by user, create, cancel.</summary>
[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IPlanService _planService;

    public SubscriptionsController(ISubscriptionService subscriptionService, IPlanService planService)
    {
        _subscriptionService = subscriptionService;
        _planService = planService;
    }

    [HttpGet("user/{userId:guid}")]
    public ActionResult<IReadOnlyList<Subscription>> GetByUser(Guid userId)
    {
        return Ok(_subscriptionService.GetSubscriptionsByUser(userId));
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Subscription> GetById(Guid id)
    {
        var sub = _subscriptionService.GetSubscriptionById(id);
        if (sub == null)
            return NotFound();
        return Ok(sub);
    }

    [HttpPost]
    public ActionResult<Subscription> Subscribe([FromBody] SubscribeRequest request)
    {
        try
        {
            var subscription = _subscriptionService.Subscribe(request.UserId, request.PlanId);
            return CreatedAtAction(nameof(GetById), new { id = subscription.Id }, subscription);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public IActionResult Cancel(Guid id)
    {
        try
        {
            _subscriptionService.CancelSubscription(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class SubscribeRequest
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
}
