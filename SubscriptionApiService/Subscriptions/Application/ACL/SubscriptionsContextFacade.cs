using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Model.Commands;
using SubscriptionApiService.Subscriptions.Domain.Services.Commands;
using SubscriptionApiService.Subscriptions.Interfaces.ACL;

namespace SubscriptionApiService.Subscriptions.Application.ACL;

public class SubscriptionsContextFacade(
    ISubscriptionCommandService subscriptionCommandService
    ): ISubscriptionsContextFacade
{
    public async Task<Subscription?> CreateSubscription(int userId, int? planId, DateOnly? startDate, DateOnly? endDate, string? status)
    {
        var subscription = new CreateSubscriptionCommand(userId, planId, startDate, endDate, status);
        return await subscriptionCommandService.Handle(subscription);
    }
}