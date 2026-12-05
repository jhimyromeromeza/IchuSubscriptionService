using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Model.Commands;

namespace SubscriptionApiService.Subscriptions.Domain.Services.Commands;

public interface ISubscriptionCommandService
{
    // create subscription
    Task<Subscription?> Handle(CreateSubscriptionCommand command);
    // update subscription
    Task<bool> Handle(UpdateSubscriptionCommand command);
    // Delete Subcription
    Task<bool> Handle(DeleteSubscriptionByUserIdCommand command);
    //vd
    public Task<bool> Handle(SubscribeUserCommand command, CancellationToken cancellationToken = default);
}