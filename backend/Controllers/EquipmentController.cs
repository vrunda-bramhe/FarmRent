
using System.Security.Claims;
using FarmRent.Api.Data;
using FarmRent.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Controllers;

[ApiController]
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public EquipmentController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/equipment -> all equipment (login required)
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(int? ownerId)
    {
        var query = _db.Equipment.Include(e => e.Owner).AsQueryable();

        if (ownerId != null)
        {
            query = query.Where(e => e.OwnerId == ownerId);
        }

        var list = await query.OrderByDescending(e => e.Id).ToListAsync();
        return Ok(list);
    }

    // GET api/equipment/mine -> currently logged-in owner's equipment
    [Authorize(Roles = "Owner")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var list = await _db.Equipment
            .Include(e => e.Owner)
            .Where(e => e.OwnerId == currentUserId.Value)
            .OrderByDescending(e => e.Id)
            .ToListAsync();

        return Ok(list);
    }

    // GET api/equipment/5 -> single equipment details (login required)
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var equipment = await _db.Equipment
            .Include(e => e.Owner)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        return Ok(equipment);
    }

    // POST api/equipment
    [Authorize(Roles = "Owner")]
    [HttpPost]
    public async Task<IActionResult> Create(EquipmentRequest input)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var owner = await _db.Users.FindAsync(currentUserId.Value);
        if (owner == null || owner.Role != "Owner")
        {
            return Forbid();
        }

        if (!Districts.All.Contains(input.District))
        {
            return BadRequest(new { message = "Please select a Maharashtra district." });
        }

        var equipment = new Equipment { OwnerId = currentUserId.Value };
        CopyFields(input, equipment);

        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = equipment.Id }, equipment);
    }

    // PUT api/equipment/5
    [Authorize(Roles = "Owner")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, EquipmentRequest input)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        if (equipment.OwnerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only edit your own equipment." });
        }

        if (!Districts.All.Contains(input.District))
        {
            return BadRequest(new { message = "Please select a Maharashtra district." });
        }

        CopyFields(input, equipment);
        await _db.SaveChangesAsync();

        return Ok(equipment);
    }

    // DELETE api/equipment/5
    [Authorize(Roles = "Owner")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        if (equipment.OwnerId != currentUserId.Value)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only delete your own equipment." });
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasActiveBooking = await _db.Bookings.AnyAsync(b =>
            b.EquipmentId == id &&
            b.EndDate >= today &&
            (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Accepted));

        if (hasActiveBooking)
        {
            return BadRequest(new { message = "This equipment has pending or accepted bookings, so it cannot be deleted." });
        }

        _db.Equipment.Remove(equipment);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Equipment deleted." });
    }

    private static void CopyFields(EquipmentRequest from, Equipment to)
    {
        to.EquipmentName = from.EquipmentName.Trim();
        to.Category = from.Category;
        to.Description = from.Description.Trim();
        to.RentPerDay = from.RentPerDay;
        to.District = from.District;
        to.Taluka = from.Taluka;
        to.Village = from.Village;
        to.ImageUrl = from.ImageUrl;
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
