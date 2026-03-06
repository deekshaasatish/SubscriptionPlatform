using FiniteLoop.Core.Interfaces;
using FiniteLoop.Core.Models;

namespace FiniteLoop.Services;

/// <summary>Plan CRUD and retrieval.</summary>
public class PlanService : IPlanService
{
    private readonly List<Plan> _plans = new();
    private readonly object _lock = new();

    public PlanService()
    {
        SeedPlans();
    }

    private void SeedPlans()
    {
        _plans.Add(new Plan
        {
            Id = Guid.NewGuid(),
            Name = "Basic",
            Description = "Essential features for individuals",
            PricePerMonth = 9.99m,
            BillingCycleMonths = 1,
            IsActive = true
        });
        _plans.Add(new Plan
        {
            Id = Guid.NewGuid(),
            Name = "Pro",
            Description = "Advanced features for power users",
            PricePerMonth = 19.99m,
            BillingCycleMonths = 1,
            IsActive = true
        });
        _plans.Add(new Plan
        {
            Id = Guid.NewGuid(),
            Name = "Enterprise",
            Description = "Full access for teams",
            PricePerMonth = 49.99m,
            BillingCycleMonths = 1,
            IsActive = true
        });
    }

    public IReadOnlyList<Plan> GetAllPlans()
    {
        lock (_lock)
            return _plans.Where(p => p.IsActive).ToList();
    }

    public Plan? GetPlanById(Guid id)
    {
        lock (_lock)
            return _plans.FirstOrDefault(p => p.Id == id);
    }

    public Plan CreatePlan(string name, string description, decimal pricePerMonth, int billingCycleMonths = 1)
    {
        var plan = new Plan
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            PricePerMonth = pricePerMonth,
            BillingCycleMonths = billingCycleMonths,
            IsActive = true
        };
        lock (_lock)
            _plans.Add(plan);
        return plan;
    }
}
