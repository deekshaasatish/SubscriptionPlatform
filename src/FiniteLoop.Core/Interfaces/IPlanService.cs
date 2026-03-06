using FiniteLoop.Core.Models;

namespace FiniteLoop.Core.Interfaces;

/// <summary>Plan-related operations.</summary>
public interface IPlanService
{
    IReadOnlyList<Plan> GetAllPlans();
    Plan? GetPlanById(Guid id);
    Plan CreatePlan(string name, string description, decimal pricePerMonth, int billingCycleMonths = 1);
}
