namespace SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;

public interface IPaymentSimulator
{
    Task<bool> ProcessPaymentAsync(
        string phoneNumber,
        string otp,
        decimal amount,
        CancellationToken cancellationToken = default
    );
}