using FiniteLoop.Core.Models;

namespace FiniteLoop.Core.Interfaces;

/// <summary>Subscription lifecycle and business rules: subscribe, cancel, list by user.</summary>
public interface ISubscriptionService
{
    IReadOnlyList<Subscription> GetSubscriptionsByUser(Guid userId);
    Subscription? GetSubscriptionById(Guid id);
    Subscription Subscribe(Guid userId, Guid planId);
    void CancelSubscription(Guid subscriptionId);
}
