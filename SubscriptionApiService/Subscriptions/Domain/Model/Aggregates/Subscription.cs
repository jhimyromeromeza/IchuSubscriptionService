using SubscriptionApiService.Subscriptions.Domain.Model.Commands;

namespace SubscriptionApiService.Subscriptions.Domain.Model.Aggregates;

public class Subscription
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? PlanId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Status { get; set; }

    public Subscription() { }

    public Subscription(CreateSubscriptionCommand command)
    {
        this.UserId = command.UserId;
        this.PlanId = command.PlanId;
        this.StartDate = command.StartDate;
        this.EndDate = command.EndDate;
        this.Status = command.Status;
    }
    
    public void Activate(int planId, int durationDays)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        PlanId = planId;
        StartDate = today;
        EndDate = today.AddDays(durationDays);
        Status = "Active";
    }

    public Subscription(UpdateSubscriptionCommand command)
    {
        this.UserId = command.UserId;
        this.PlanId = command.PlanId;
        this.StartDate = command.StartDate;
        this.EndDate = command.EndDate;
        this.Status = command.Status;
    }
    
    public void MarkPaymentFailed()
    {
        Status = "PaymentFailed";
    }
}
