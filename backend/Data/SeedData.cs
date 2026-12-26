using FarmRent.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Data;

public static class SeedData
{
    private static readonly string[] DemoEmails =
    {
        "ramesh@example.com",
        "sunita@example.com",
        "ganesh@example.com",
        "kavita@example.com"
    };

    // Safely seeds demo users/equipment on an empty database, or populates
    // missing password hashes for the four existing demo users without dropping
    // or altering existing equipment/booking records.
    public static async Task AddDemoDataAsync(AppDbContext db, string? demoPassword, ILogger? logger = null)
    {
        var hasher = new PasswordHasher<User>();

        if (await db.Users.AnyAsync())
        {
            var demoUsersWithoutPassword = await db.Users
                .Where(u => DemoEmails.Contains(u.Email) && u.PasswordHash == "")
                .ToListAsync();

            if (demoUsersWithoutPassword.Count == 0)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(demoPassword))
            {
                logger?.LogWarning(
                    "Found {Count} existing demo user(s) without a password hash. " +
                    "Set SeedData:DemoPassword (or env var SeedData__DemoPassword) and restart to enable login for them.",
                    demoUsersWithoutPassword.Count);
                return;
            }

            foreach (var user in demoUsersWithoutPassword)
            {
                user.PasswordHash = hasher.HashPassword(user, demoPassword);
            }

            await db.SaveChangesAsync();
            logger?.LogInformation("Initialized password hashes for {Count} existing demo user(s).", demoUsersWithoutPassword.Count);
            return;
        }

        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            logger?.LogWarning(
                "Skipping initial demo user seeding because SeedData:DemoPassword (or env var SeedData__DemoPassword) is not configured.");
            return;
        }

        var ramesh = new User { Name = "Ramesh Patil", Email = "ramesh@example.com", Role = "Owner" };
        var sunita = new User { Name = "Sunita Deshmukh", Email = "sunita@example.com", Role = "Owner" };
        var ganesh = new User { Name = "Ganesh Jadhav", Email = "ganesh@example.com", Role = "Farmer" };
        var kavita = new User { Name = "Kavita Shinde", Email = "kavita@example.com", Role = "Farmer" };

        foreach (var user in new[] { ramesh, sunita, ganesh, kavita })
        {
            user.PasswordHash = hasher.HashPassword(user, demoPassword);
            db.Users.Add(user);
        }

        db.Equipment.Add(new Equipment
        {
            EquipmentName = "Mahindra 575 DI Tractor",
            Category = "Tractor",
            Description = "45 HP tractor in good condition. Suitable for ploughing and haulage.",
            RentPerDay = 2500,
            District = "Nagpur",
            Taluka = "Hingna",
            Owner = ramesh
        });
        db.Equipment.Add(new Equipment
        {
            EquipmentName = "Rotavator 6 ft",
            Category = "Tillage",
            Description = "Tractor mounted rotavator for soil preparation.",
            RentPerDay = 1200,
            District = "Pune",
            Taluka = "Baramati",
            Owner = ramesh
        });
        db.Equipment.Add(new Equipment
        {
            EquipmentName = "Combine Harvester",
            Category = "Harvester",
            Description = "Multi-crop harvester for wheat and soybean.",
            RentPerDay = 8000,
            District = "Nashik",
            Taluka = "Niphad",
            Owner = sunita
        });
        db.Equipment.Add(new Equipment
        {
            EquipmentName = "Battery Sprayer",
            Category = "Sprayer",
            Description = "16 litre battery operated knapsack sprayer.",
            RentPerDay = 200,
            District = "Amravati",
            Owner = sunita
        });

        await db.SaveChangesAsync();
    }
}
