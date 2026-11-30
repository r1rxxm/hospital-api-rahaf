using HospitalApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Data;

// Creating 3 DEMO accounts to log in straight away

public static class UserSeeder
{
    public static async Task SeedAsync(HospitalDbContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<User>();

        User Create(string username, string password, UserRole role)
        {
            var user = new User { Username = username, Role = role };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

        context.Users.AddRange(
            Create("admin", "Admin123", UserRole.Admin),
            Create("reception", "Reception123", UserRole.Receptionist),
            Create("doctor", "Doctor123", UserRole.Doctor));

        await context.SaveChangesAsync();
    }
}