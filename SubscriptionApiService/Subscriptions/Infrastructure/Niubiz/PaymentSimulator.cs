using SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;

namespace SubscriptionApiService.Subscriptions.Infrastructure.Niubiz;

public class PaymentSimulator : IPaymentSimulator
{
    public async Task<bool> ProcessPaymentAsync(
        string phoneNumber,
        string otp,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        // Simular el tiempo de procesamiento del pago
        await Task.Delay(1000, cancellationToken);

        // Validar monto
        if (amount <= 0)
            return false;

        // Validar número de celular peruano
        if (string.IsNullOrWhiteSpace(phoneNumber) ||
            phoneNumber.Length != 9 ||
            !phoneNumber.StartsWith("9"))
        {
            return false;
        }

        // OTP de prueba
        const string validOtp = "123456";

        // Simular aprobación o rechazo
        return otp == validOtp;
    }
}