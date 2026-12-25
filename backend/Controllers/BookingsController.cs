using FarmRent.Api.Data;
using FarmRent.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/bookings/farmer/3  -> requests sent by a farmer
    [HttpGet("farmer/{farmerId}")]
    public async Task<IActionResult> GetForFarmer(int farmerId)
    {
        var bookings = await _db.Bookings
            .Include(b => b.Equipment)
            .Where(b => b.FarmerId == farmerId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        return Ok(bookings);
    }

    // GET api/bookings/owner/1  -> requests received by an owner
    [HttpGet("owner/{ownerId}")]
    public async Task<IActionResult> GetForOwner(int ownerId)
    {
        var bookings = await _db.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Farmer)
            .Where(b => b.Equipment!.OwnerId == ownerId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        return Ok(bookings);
    }

    // POST api/bookings
    [HttpPost]
    public async Task<IActionResult> Create(BookingRequest request)
    {
        var equipment = await _db.Equipment.FindAsync(request.EquipmentId);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        var farmer = await _db.Users.FindAsync(request.FarmerId);
        if (farmer == null || farmer.Role != "Farmer")
        {
            return BadRequest(new { message = "Only a farmer can book equipment." });
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (request.StartDate < today)
        {
            return BadRequest(new { message = "Start date cannot be in the past." });
        }

        if (request.EndDate < request.StartDate)
        {
            return BadRequest(new { message = "End date cannot be before start date." });
        }

        if (await IsAlreadyBooked(request.EquipmentId, request.StartDate, request.EndDate))
        {
            return BadRequest(new { message = "The equipment is already booked for these dates." });
        }

        // Both the start day and the end day are charged
        int days = request.EndDate.DayNumber - request.StartDate.DayNumber + 1;

        var booking = new Booking
        {
            EquipmentId = request.EquipmentId,
            FarmerId = request.FarmerId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalAmount = days * equipment.RentPerDay,
            Status = BookingStatus.Pending
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, booking);
    }

    // PUT api/bookings/7/accept?ownerId=1
    [HttpPut("{id}/accept")]
    public async Task<IActionResult> Accept(int id, int ownerId)
    {
        var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        if (booking.Equipment!.OwnerId != ownerId || booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { message = "Only your own pending requests can be accepted." });
        }

        if (booking.StartDate < DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { message = "The start date has passed. Please reject this request." });
        }

        // Another request for the same dates may have been accepted already
        if (await IsAlreadyBooked(booking.EquipmentId, booking.StartDate, booking.EndDate))
        {
            return BadRequest(new { message = "These dates overlap with a booking you already accepted." });
        }

        booking.Status = BookingStatus.Accepted;
        await _db.SaveChangesAsync();

        return Ok(booking);
    }

    // PUT api/bookings/7/reject?ownerId=1
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id, int ownerId)
    {
        var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        if (booking.Equipment!.OwnerId != ownerId || booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { message = "Only your own pending requests can be rejected." });
        }

        booking.Status = BookingStatus.Rejected;
        await _db.SaveChangesAsync();

        return Ok(booking);
    }

    // PUT api/bookings/7/cancel?farmerId=3
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, int farmerId)
    {
        var booking = await _db.Bookings.FindAsync(id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        bool canCancel = booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Accepted;
        if (booking.FarmerId != farmerId || !canCancel)
        {
            return BadRequest(new { message = "This booking cannot be cancelled." });
        }

        booking.Status = BookingStatus.Cancelled;
        await _db.SaveChangesAsync();

        return Ok(booking);
    }

    // Two date ranges overlap when each one starts before the other ends
    private async Task<bool> IsAlreadyBooked(int equipmentId, DateOnly start, DateOnly end)
    {
        return await _db.Bookings.AnyAsync(b =>
            b.EquipmentId == equipmentId &&
            b.Status == BookingStatus.Accepted &&
            b.StartDate <= end &&
            start <= b.EndDate);
    }
}
