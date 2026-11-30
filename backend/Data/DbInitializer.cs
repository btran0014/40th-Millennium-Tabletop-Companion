using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, IConfiguration configuration)
    {
        // Ensure any pending migrations are applied automatically on startup
        await context.Database.MigrateAsync();

        // Check if an Admin account already exists
        bool adminExists = await context.Users.AnyAsync(u => u.Role == "Admin");
        if (adminExists)
        {
            return;
        }

        string username = configuration["AdminSeed:Username"] ?? "admin";
        string email = configuration["AdminSeed:Email"] ?? "admin@40kcompanion.local";
        string password = configuration["AdminSeed:Password"]
            ?? throw new InvalidOperationException("AdminSeed:Password is missing from configuration.");

        var adminUser = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }
}