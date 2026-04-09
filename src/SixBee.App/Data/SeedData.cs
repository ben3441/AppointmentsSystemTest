using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SixBee.App.Models;

namespace SixBee.App.Data;

public static class SeedData
{
    public static void Initialise(AppDbContext db)
    {
        if (db.AdminUsers.Any())
            return;

        var hasher = new PasswordHasher<AdminUser>();
        var admin = new AdminUser
        {
            Email = "admin@sixbee.co.uk"
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        db.AdminUsers.Add(admin);
        db.SaveChanges();
    }
}
