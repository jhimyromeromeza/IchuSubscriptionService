namespace SubscriptionApiService.Subscriptions.Infrastructure.Plans;

public interface IPlansClient
{
    Task<PlanResponse?> GetByIdAsync(
        int planId,
        CancellationToken cancellationToken = default
    );
}