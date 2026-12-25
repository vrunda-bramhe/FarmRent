namespace FarmRent.Api.Models;

// The data React sends to create a booking.
// Total amount and status are decided by the server, not by the browser.
public class BookingRequest
{
    public int EquipmentId { get; set; }
    public int FarmerId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
