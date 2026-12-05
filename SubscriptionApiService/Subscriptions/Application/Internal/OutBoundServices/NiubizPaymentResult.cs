namespace SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;

public record NiubizPaymentResult(
    bool Approved,
    string? TransactionId,
    string? Message
    );