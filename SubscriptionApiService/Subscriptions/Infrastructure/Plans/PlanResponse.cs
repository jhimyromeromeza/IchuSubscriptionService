namespace SubscriptionApiService.Subscriptions.Infrastructure.Plans;

public record PlanResponse(
    int Id,
    string Name,
    decimal Price,
    int DurationDays,
    bool IsActive
);