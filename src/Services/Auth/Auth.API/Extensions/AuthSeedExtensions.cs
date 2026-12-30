using Articles.Abstractions.Enums;
using Articles.Security;
using Auth.Domain.Persons;
using Auth.Persistence;
using Microsoft.AspNetCore.Identity;

namespace Auth.API.Extensions;

public static class AuthSeedExtensions
{
    public static async Task SeedAdminUserAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        if (db.Users.Any())
            return;

        var person = new Person
        {
            FirstName = "Admin",
            LastName = "User",
            Gender = Gender.Male,
            Email = "admin@articles.com"
        };
        db.Persons.Add(person);
        await db.SaveChangesAsync();

        var adminUser = new User
        {
            UserName = "admin@articles.com",
            Email = "admin@articles.com",
            PersonId = person.Id,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Password123!");
        await userManager.AddToRoleAsync(adminUser, Role.UserAdmin);

        person.AssignUser(adminUser);
        await db.SaveChangesAsync();
    }
}