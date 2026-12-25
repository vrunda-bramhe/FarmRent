using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmRent.Api.Models;

public class Booking
{
    public int Id { get; set; } // this is the BookingId

    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public int FarmerId { get; set; }
    public User? Farmer { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    [Column(TypeName = "numeric(12,2)")]
    public decimal TotalAmount { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = BookingStatus.Pending;
}

public static class BookingStatus
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";
}
