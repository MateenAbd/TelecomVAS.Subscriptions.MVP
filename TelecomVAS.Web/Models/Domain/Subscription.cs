using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class Subscription
{
    public long Id { get; set; }

    [Required]
    public long SubscriberId { get; set; }

    [Required]
    public int PlanId { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    // Stored as DATE in DB; handled as UTC date in code
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

    public DateTime? NextBillingDate { get; set; }

    public DateTime? EndDate { get; set; }
}