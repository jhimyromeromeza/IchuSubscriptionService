namespace SubscriptionApiService.Subscriptions.Infrastructure.Plans;

public class PlansClient(HttpClient httpClient) : IPlansClient
{
    public async Task<PlanResponse?> GetByIdAsync(
        int planId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<PlanResponse>(
            $"/api/v1/Plan/plan/{planId}",
            cancellationToken
        );
    }
}