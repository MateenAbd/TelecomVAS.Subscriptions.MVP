using System.ComponentModel.DataAnnotations;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Models.DTOs;

public class SubscriptionCreateDto
{
    [Required]
    public long SubscriberId { get; set; }

    [Required]
    public int PlanId { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    public DateTime? StartDate { get; set; }

    public DateTime? NextBillingDate { get; set; }
}