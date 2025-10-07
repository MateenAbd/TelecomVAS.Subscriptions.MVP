using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.DTOs;

public class DlrDto
{
    [Required, StringLength(64)]
    public string ProviderMsgId { get; set; } = string.Empty;

    [Required, StringLength(32)]
    public string Status { get; set; } = string.Empty;

    public DateTime? Timestamp { get; set; }

    public string? Raw { get; set; }
}