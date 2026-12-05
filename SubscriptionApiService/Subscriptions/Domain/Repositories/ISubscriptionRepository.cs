using SubscriptionApiService.Shared.Domain.Repositories;
using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;

namespace SubscriptionApiService.Subscriptions.Domain.Repositories;

public interface ISubscriptionRepository: IBaseRepository<Subscription>
{
    Task<Subscription?> FindByUserIdAsync(int userId);
    Task<int> RemoveByUserIdAsync(int userId);
}