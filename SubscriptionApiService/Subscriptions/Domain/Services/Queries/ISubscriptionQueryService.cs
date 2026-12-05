using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Model.Queries;

namespace SubscriptionApiService.Subscriptions.Domain.Services.Queries;

public interface ISubscriptionQueryService
{
    // Get subscription
    Task<Subscription?> Handle(GetSubscriptionByUserIdQuery query);
    
}