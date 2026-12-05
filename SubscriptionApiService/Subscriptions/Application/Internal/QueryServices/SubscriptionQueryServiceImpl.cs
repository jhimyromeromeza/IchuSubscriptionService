using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Model.Queries;
using SubscriptionApiService.Subscriptions.Domain.Repositories;
using SubscriptionApiService.Subscriptions.Domain.Services.Queries;

namespace SubscriptionApiService.Subscriptions.Application.Internal.QueryServices;

public class SubscriptionQueryServiceImpl(
    ISubscriptionRepository subscriptionRepository
    ): ISubscriptionQueryService
{
    public async Task<Subscription?> Handle(GetSubscriptionByUserIdQuery query)
    {
        return await subscriptionRepository.FindByUserIdAsync(query.UserId);
    }
}