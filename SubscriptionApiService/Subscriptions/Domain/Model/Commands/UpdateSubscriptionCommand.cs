namespace SubscriptionApiService.Subscriptions.Domain.Model.Commands;

public record UpdateSubscriptionCommand(
    int UserId,
    int PlanId,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status 
    );