
using System.Security.Claims;
using FarmRent.Api.Data;
using FarmRent.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmRent.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/users/me -> currently logged-in user from JWT claims
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        var user = await _db.Users.FindAsync(userId.Value);

        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        return Ok(UserDto.FromUser(user));
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
