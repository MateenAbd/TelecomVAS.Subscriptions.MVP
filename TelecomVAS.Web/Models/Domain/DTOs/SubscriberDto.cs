using System.ComponentModel.DataAnnotations;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Models.DTOs;

public class SubscriberDto
{
    [Required, StringLength(20)]
    public string Msisdn { get; set; } = string.Empty;

    public SubscriberStatus Status { get; set; } = SubscriberStatus.Active;

    [StringLength(200)]
    public string? Notes { get; set; }
}