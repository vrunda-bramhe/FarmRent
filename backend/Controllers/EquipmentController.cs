using FarmRent.Api.Data;
using FarmRent.Api.Models;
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

    // GET api/equipment            -> all equipment
    // GET api/equipment?ownerId=1  -> one owner's equipment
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

    // GET api/equipment/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var equipment = await _db.Equipment.Include(e => e.Owner).FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        return Ok(equipment);
    }

    // POST api/equipment
    [HttpPost]
    public async Task<IActionResult> Create(Equipment input)
    {
        var owner = await _db.Users.FindAsync(input.OwnerId);
        if (owner == null || owner.Role != "Owner")
        {
            return BadRequest(new { message = "Only an equipment owner can add equipment." });
        }

        if (!Districts.All.Contains(input.District))
        {
            return BadRequest(new { message = "Please select a Maharashtra district." });
        }

        var equipment = new Equipment { OwnerId = input.OwnerId };
        CopyFields(input, equipment);

        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = equipment.Id }, equipment);
    }

    // PUT api/equipment/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Equipment input)
    {
        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        // Simple demo check. This is NOT real security, because there is no login.
        if (equipment.OwnerId != input.OwnerId)
        {
            return BadRequest(new { message = "You can only edit your own equipment." });
        }

        if (!Districts.All.Contains(input.District))
        {
            return BadRequest(new { message = "Please select a Maharashtra district." });
        }

        CopyFields(input, equipment);
        await _db.SaveChangesAsync();

        return Ok(equipment);
    }

    // DELETE api/equipment/5?ownerId=1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, int ownerId)
    {
        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        if (equipment.OwnerId != ownerId)
        {
            return BadRequest(new { message = "You can only delete your own equipment." });
        }

        // Do not delete equipment that a farmer is still waiting for or has booked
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

    // Used by both Create and Update
    private static void CopyFields(Equipment from, Equipment to)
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
}
