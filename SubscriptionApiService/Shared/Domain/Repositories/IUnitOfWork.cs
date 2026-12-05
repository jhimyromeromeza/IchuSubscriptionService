namespace SubscriptionApiService.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync();
}