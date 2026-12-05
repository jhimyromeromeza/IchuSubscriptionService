using System.Text.Json;

namespace SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;

public interface INiubizService
{
    Task<JsonElement> PayWithYapeAsync(
        string phoneNumber,
        string otp,
        string purchaseNumber,
        decimal amount,
        CancellationToken cancellationToken = default
    );
}