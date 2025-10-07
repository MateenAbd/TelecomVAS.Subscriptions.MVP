using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class Charge
{
    public long Id { get; set; }

    [Required]
    public long SubscriptionId { get; set; }

    [Range(0, 9999999)]
    public decimal Amount { get; set; }

    [StringLength(3)]
    public string Currency { get; set; } = "USD";

    public ChargeStatus Status { get; set; } = ChargeStatus.Pending;

    public int AttemptCount { get; set; }

    public DateTime BillingDate { get; set; } = DateTime.UtcNow.Date;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }

    [StringLength(200)]
    public string? FailureReason { get; set; }
}