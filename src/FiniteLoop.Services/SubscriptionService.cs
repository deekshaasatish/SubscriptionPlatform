using FiniteLoop.Core.Interfaces;
using FiniteLoop.Core.Models;

namespace FiniteLoop.Services;

/// <summary>Subscription business logic: subscribe, cancel, validation.</summary>
public class SubscriptionService : ISubscriptionService
{
    private readonly List<Subscription> _subscriptions = new();
    private readonly IPlanService _planService;
    private readonly object _lock = new();

    public SubscriptionService(IPlanService planService)
    {
        _planService = planService;
    }

    public IReadOnlyList<Subscription> GetSubscriptionsByUser(Guid userId)
    {
        lock (_lock)
            return _subscriptions.Where(s => s.UserId == userId).ToList();
    }

    public Subscription? GetSubscriptionById(Guid id)
    {
        lock (_lock)
            return _subscriptions.FirstOrDefault(s => s.Id == id);
    }

    /// <summary>Validates plan and creates subscription; enforces one active per user per plan.</summary>
    public Subscription Subscribe(Guid userId, Guid planId)
    {
        var plan = _planService.GetPlanById(planId);
        if (plan == null)
            throw new InvalidOperationException("Plan not found.");
        if (!plan.IsActive)
            throw new InvalidOperationException("Plan is not available for subscription.");

        lock (_lock)
        {
            var existing = _subscriptions
                .FirstOrDefault(s => s.UserId == userId && s.PlanId == planId && s.Status == SubscriptionStatus.Active);
            if (existing != null)
                throw new InvalidOperationException("User already has an active subscription to this plan.");
        }

        var subscription = new Subscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PlanId = planId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = null,
            CreatedAt = DateTime.UtcNow
        };

        lock (_lock)
            _subscriptions.Add(subscription);

        return subscription;
    }

    public void CancelSubscription(Guid subscriptionId)
    {
        lock (_lock)
        {
            var sub = _subscriptions.FirstOrDefault(s => s.Id == subscriptionId);
            if (sub == null)
                throw new InvalidOperationException("Subscription not found.");
            if (sub.Status != SubscriptionStatus.Active)
                throw new InvalidOperationException("Subscription is not active.");
            sub.Status = SubscriptionStatus.Cancelled;
            sub.EndDate = DateTime.UtcNow;
        }
    }
}
