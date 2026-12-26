using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FarmRent.Api.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, MaxLength(150)]
    public string Email { get; set; } = "";

    // "Owner" or "Farmer"
    [Required, MaxLength(20)]
    public string Role { get; set; } = "";

    // Securely hashed password (never serialized in API responses)
    [JsonIgnore]
    [Required]
    public string PasswordHash { get; set; } = "";
}
