namespace SubscriptionApiService.Subscriptions.Interfaces.REST.Resources;

public record SubscribeResource(
    int PlanId,
    string PhoneNumber,
    string Otp
    );