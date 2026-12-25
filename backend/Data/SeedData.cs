using FarmRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Data;

public static class SeedData
{
    // Runs at startup and does nothing if users already exist
    public static async Task AddDemoDataAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var ramesh = new User { Name = "Ramesh Patil", Email = "ramesh@example.com", Role = "Owner" };
        var sunita = new User { Name = "Sunita Deshmukh", Email = "sunita@example.com", Role = "Owner" };
        var ganesh = new User { Name = "Ganesh Jadhav", Email = "ganesh@example.com", Role = "Farmer" };
        var kavita = new User { Name = "Kavita Shinde", Email = "kavita@example.com", Role = "Farmer" };

        db.Users.Add(ramesh);
        db.Users.Add(sunita);
        db.Users.Add(ganesh);
        db.Users.Add(kavita);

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
