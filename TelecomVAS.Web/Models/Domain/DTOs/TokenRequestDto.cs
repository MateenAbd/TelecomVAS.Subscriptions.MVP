using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.DTOs;

public class TokenRequestDto
{
    [Required, StringLength(200)]
    public string ApiKey { get; set; } = string.Empty;
}