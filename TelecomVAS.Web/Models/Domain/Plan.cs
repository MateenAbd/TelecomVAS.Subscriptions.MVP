using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.Domain;

public class Plan
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Code { get; set; }

    [Range(0, 9999999)]
    public decimal Price { get; set; }

    [Range(1, 365)]
    public int PeriodDays { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}