using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmRent.Api.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string EquipmentName { get; set; } = "";

    [Required, MaxLength(50)]
    public string Category { get; set; } = "";

    [Required, MaxLength(1000)]
    public string Description { get; set; } = "";

    [Range(1, 1000000)]
    [Column(TypeName = "numeric(10,2)")]
    public decimal RentPerDay { get; set; }

    [Required, MaxLength(50)]
    public string District { get; set; } = "";

    // The "?" means these fields are optional
    [MaxLength(50)]
    public string? Taluka { get; set; }

    [MaxLength(50)]
    public string? Village { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public int OwnerId { get; set; }

    // Navigation property: the user who owns this equipment
    public User? Owner { get; set; }
}
