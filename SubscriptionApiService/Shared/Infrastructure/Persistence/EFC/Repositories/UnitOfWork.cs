using SubscriptionApiService.Shared.Domain.Repositories;
using SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Repositories;

public class UnitOfWork(AppDbContext appDbContext): IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await appDbContext.SaveChangesAsync();
    }
}