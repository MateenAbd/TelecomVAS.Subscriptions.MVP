using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class MessageOutbox
{
    public long Id { get; set; }

    [Required, StringLength(20)]
    public string ToMsisdn { get; set; } = string.Empty;

    [Required, StringLength(480)]
    public string Content { get; set; } = string.Empty;

    public MessageStatus Status { get; set; } = MessageStatus.Queued;

    public byte Priority { get; set; } = 5;

    [StringLength(64)]
    public string? ProviderMsgId { get; set; }

    [StringLength(50)]
    public string? ErrorCode { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; set; }

    public DateTime? LastAttemptAt { get; set; }

    public int AttemptCount { get; set; }

    public Guid? CorrelationId { get; set; }
}