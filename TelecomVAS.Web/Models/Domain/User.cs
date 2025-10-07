using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Username { get; set; } = string.Empty;

    public byte[]? PasswordHash { get; set; }

    public byte[]? PasswordSalt { get; set; }

    public UserRole Role { get; set; } = UserRole.Admin;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}