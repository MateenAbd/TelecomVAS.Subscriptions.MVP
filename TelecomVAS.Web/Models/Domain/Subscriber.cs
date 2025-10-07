using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class Subscriber
{
    public long Id { get; set; }

    [Required, StringLength(20)]
    public string Msisdn { get; set; } = string.Empty;

    public SubscriberStatus Status { get; set; } = SubscriberStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(200)]
    public string? Notes { get; set; }
}