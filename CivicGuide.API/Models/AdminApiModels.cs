using CivicGuide.Data;
using System.ComponentModel.DataAnnotations;

namespace CivicGuide.API.Models;

public sealed class PublicServiceOfficeInput
{
    [Required]
    [StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [StringLength(220)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(90)]
    public string City { get; set; } = string.Empty;

    [StringLength(90)]
    public string Commune { get; set; } = string.Empty;

    [StringLength(120)]
    public string OpeningHours { get; set; } = string.Empty;

    [StringLength(60)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }
}

public sealed class PublicUpdateInput
{
    [Required]
    [StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(700)]
    public string Message { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Type { get; set; } = string.Empty;

    public DateTime? PublishedAt { get; set; }
}

public sealed class ProcedureCategoryInput
{
    [Required]
    public ProcedureCategory Code { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(90)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
}
