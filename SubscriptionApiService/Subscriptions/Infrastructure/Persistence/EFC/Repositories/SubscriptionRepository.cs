using Microsoft.EntityFrameworkCore;
using SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Configuration;
using SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Repositories;
using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;
using SubscriptionApiService.Subscriptions.Domain.Repositories;

namespace SubscriptionApiService.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

public class SubscriptionRepository(AppDbContext context): BaseRepository<Subscription>(context), ISubscriptionRepository 
{
    public async Task<Subscription?> FindByUserIdAsync(int userId)
    {
        return await Context.Set<Subscription>().FirstOrDefaultAsync(s => s.UserId == userId);
    }
    public async Task<int> RemoveByUserIdAsync(int userId)
    {
        return await Context.Set<Subscription>()
            .Where(s => s.UserId == userId)
            .ExecuteDeleteAsync();
    }
    
}