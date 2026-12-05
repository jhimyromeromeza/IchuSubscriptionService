using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;

namespace SubscriptionApiService.Subscriptions.Interfaces.ACL;

public interface ISubscriptionsContextFacade
{
    Task<Subscription?> CreateSubscription(
        int userId,
        int? planId,
        DateOnly? startDate,
        DateOnly? endDate,
        string? status 
        );
}