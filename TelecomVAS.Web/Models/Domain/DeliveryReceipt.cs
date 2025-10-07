using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class DeliveryReceipt
{
    public long Id { get; set; }

    [Required, StringLength(64)]
    public string ProviderMsgId { get; set; } = string.Empty;

    [Required, StringLength(32)]
    public string Status { get; set; } = string.Empty;

    public DateTime? DeliveredAt { get; set; }

    public string? RawPayload { get; set; }

    public long? MessageOutboxId { get; set; }
}