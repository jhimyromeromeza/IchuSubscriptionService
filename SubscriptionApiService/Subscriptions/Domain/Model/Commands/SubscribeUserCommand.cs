namespace SubscriptionApiService.Subscriptions.Domain.Model.Commands;

public record SubscribeUserCommand(
    int UserId,
    int PlanId,
    string PhoneNumber,
    string Otp
    );