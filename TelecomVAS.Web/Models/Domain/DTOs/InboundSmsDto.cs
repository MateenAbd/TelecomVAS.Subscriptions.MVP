using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain.DTOs;

public class InboundSmsDto
{
    [Required, StringLength(20)]
    public string Msisdn { get; set; } = string.Empty;

    [Required, StringLength(480)]
    public string Text { get; set; } = string.Empty;

    // Optional in MVP, kept for future use
    [StringLength(100)]
    public string? Provider { get; set; }

    [StringLength(128)]
    public string? MessageId { get; set; }

    public DateTime? ReceivedAt { get; set; }
}