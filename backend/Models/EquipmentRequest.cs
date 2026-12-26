using System.ComponentModel.DataAnnotations;

namespace FarmRent.Api.Models;

// Data React sends to create or update equipment.
// OwnerId is always read from the authenticated user's JWT claims.
public class EquipmentRequest
{
    [Required, MaxLength(100)]
    public string EquipmentName { get; set; } = "";

    [Required, MaxLength(50)]
    public string Category { get; set; } = "";

    [Required, MaxLength(1000)]
    public string Description { get; set; } = "";

    [Range(1, 1000000)]
    public decimal RentPerDay { get; set; }

    [Required, MaxLength(50)]
    public string District { get; set; } = "";

    [MaxLength(50)]
    public string? Taluka { get; set; }

    [MaxLength(50)]
    public string? Village { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}
