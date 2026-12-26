using System.Security.Claims;
using FarmRent.Api.Data;
using FarmRent.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/bookings/farmer -> requests sent by the currently logged-in farmer
    [Authorize(Roles = "Farmer")]
    [HttpGet("farmer")]
    public async Task<IActionResult> GetMyBookings()
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var bookings = await _db.Bookings
            .Include(b => b.Equipment)
            .Where(b => b.FarmerId == currentUserId.Value)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        return Ok(bookings);
    }

    // GET api/bookings/farmer/3 -> kept for compatibility, strictly checks JWT claim
    [Authorize(Roles = "Farmer")]
    [HttpGet("farmer/{farmerId}")]
    public async Task<IActionResult> GetForFarmer(int farmerId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        if (farmerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only view your own bookings." });
        }

        return await GetMyBookings();
    }

    // GET api/bookings/owner -> requests received by the currently logged-in owner
    [Authorize(Roles = "Owner")]
    [HttpGet("owner")]
    public async Task<IActionResult> GetReceivedRequests()
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var bookings = await _db.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Farmer)
            .Where(b => b.Equipment!.OwnerId == currentUserId.Value)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        return Ok(bookings);
    }

    // GET api/bookings/owner/1 -> kept for compatibility, strictly checks JWT claim
    [Authorize(Roles = "Owner")]
    [HttpGet("owner/{ownerId}")]
    public async Task<IActionResult> GetForOwner(int ownerId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        if (ownerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only view requests for your own equipment." });
        }

        return await GetReceivedRequests();
    }

    // POST api/bookings
    [Authorize(Roles = "Farmer")]
    [HttpPost]
    public async Task<IActionResult> Create(BookingRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var equipment = await _db.Equipment.FindAsync(request.EquipmentId);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        var farmer = await _db.Users.FindAsync(currentUserId.Value);
        if (farmer == null || farmer.Role != "Farmer")
        {
            return Forbid();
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
            FarmerId = currentUserId.Value,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalAmount = days * equipment.RentPerDay,
            Status = BookingStatus.Pending
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, booking);
    }

    // PUT api/bookings/7/accept
    [Authorize(Roles = "Owner")]
    [HttpPut("{id}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        if (booking.Equipment!.OwnerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only accept requests for your own equipment." });
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { message = "Only pending requests can be accepted." });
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

    // PUT api/bookings/7/reject
    [Authorize(Roles = "Owner")]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        if (booking.Equipment!.OwnerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only reject requests for your own equipment." });
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { message = "Only pending requests can be rejected." });
        }

        booking.Status = BookingStatus.Rejected;
        await _db.SaveChangesAsync();

        return Ok(booking);
    }

    // PUT api/bookings/7/cancel
    [Authorize(Roles = "Farmer")]
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var booking = await _db.Bookings.FindAsync(id);

        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        if (booking.FarmerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only cancel your own bookings." });
        }

        bool canCancel = booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Accepted;
        if (!canCancel)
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

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
