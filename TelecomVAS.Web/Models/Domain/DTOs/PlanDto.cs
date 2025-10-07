using System.ComponentModel.DataAnnotations;

namespace TelecomVAS.Web.Models.DTOs;

public class PlanDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Code { get; set; }

    [Range(0, 9999999)]
    public decimal Price { get; set; }

    [Range(1, 365)]
    public int PeriodDays { get; set; }

    public bool IsActive { get; set; } = true;
}