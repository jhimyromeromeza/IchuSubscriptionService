using SubscriptionApiService.Shared.Domain.Repositories;
using SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;
using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Model.Commands;
using SubscriptionApiService.Subscriptions.Domain.Repositories;
using SubscriptionApiService.Subscriptions.Domain.Services.Commands;
using SubscriptionApiService.Subscriptions.Infrastructure.Plans;

namespace SubscriptionApiService.Subscriptions.Application.Internal.CommandServices;

public class SubscriptionCommandServiceImpl(
    ISubscriptionRepository subscriptionRepository,
    IUnitOfWork unitOfWork,
    IPlansClient plansClient,
    IPaymentSimulator paymentSimulator
    ): ISubscriptionCommandService
{
    public async Task<Subscription?> Handle(CreateSubscriptionCommand command)
    {
        var subscription = new Subscription(command);
        try
        {
            await subscriptionRepository.AddAsync(subscription);
            await unitOfWork.CompleteAsync();
            return subscription;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    public async Task<bool> Handle(UpdateSubscriptionCommand command)
    {
        var subscriptionUpdated = new Subscription(command);
        try
        {
            subscriptionRepository.Remove(subscriptionUpdated);
            await unitOfWork.CompleteAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<bool> Handle(DeleteSubscriptionByUserIdCommand command)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> Handle(
        SubscribeUserCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Buscar la suscripción existente del usuario
        var subscription = await subscriptionRepository
            .FindByUserIdAsync(command.UserId);

        if (subscription is null)
            throw new Exception("Subscription not found");

        // 2. Verificar si ya tiene una suscripción activa
        if (subscription.Status == "Active")
            throw new Exception("User already has an active subscription");

        // 3. Consultar el plan en el microservicio Plans
        var plan = await plansClient.GetByIdAsync(
            command.PlanId,
            cancellationToken
        );

        if (plan is null || !plan.IsActive)
            throw new Exception("Plan not found or inactive");

        // 4. Simular el procesamiento del pago
        var paymentApproved = await paymentSimulator.ProcessPaymentAsync(
            phoneNumber: command.PhoneNumber,
            otp: command.Otp,
            amount: plan.Price,
            cancellationToken: cancellationToken
        );

        // 5. Si el pago falla, no activar la suscripción
        if (!paymentApproved)
        {
            Console.WriteLine("Simulated payment rejected.");

            return false;
        }

        // 6. Activar la suscripción
        subscription.Activate(
            plan.Id,
            plan.DurationDays
        );

        // 7. Guardar los cambios en PostgreSQL
        await unitOfWork.CompleteAsync();

        return true;
    }
}