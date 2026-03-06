namespace FiniteLoop.Core.Models;

/// <summary>
/// Represents a subscription plan (e.g. Basic, Pro, Enterprise).
/// </summary>
public class Plan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerMonth { get; set; }
    public int BillingCycleMonths { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
