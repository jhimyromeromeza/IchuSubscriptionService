namespace SubscriptionApiService.Subscriptions.Domain.Model.Commands;

public record CreateSubscriptionCommand(
    int UserId,
    int? PlanId,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Status 
    );