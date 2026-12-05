using Microsoft.EntityFrameworkCore;
using SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;

namespace SubscriptionApiService.Subscriptions.Infrastructure.Persistence.EFC.Configuration;

public static class ModelBuilderExtensions
{
    public static void ApplySubscriptionConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Subscription>().HasKey(s => s.Id);
        builder.Entity<Subscription>().Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Subscription>().Property(s => s.UserId);
        builder.Entity<Subscription>().Property(s => s.PlanId);
        builder.Entity<Subscription>().Property(s => s.StartDate);
        builder.Entity<Subscription>().Property(s => s.EndDate);
        builder.Entity<Subscription>().Property(s => s.Status);

    }
}