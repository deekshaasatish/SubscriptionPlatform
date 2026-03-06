namespace FiniteLoop.Core.Models;

/// <summary>
/// Represents a user's subscription to a plan.
/// </summary>
public class Subscription
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum SubscriptionStatus
{
    Active,
    Cancelled,
    Expired,
    Pending
}
