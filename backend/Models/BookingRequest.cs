namespace FarmRent.Api.Models;

// The data React sends to create a booking.
// FarmerId, total amount and status are decided by the server from JWT claims and equipment data.
public class BookingRequest
{
    public int EquipmentId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
