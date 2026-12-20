using CourseManagement.Api.Data;
using CourseManagement.Api.Models;
using CourseManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Tools;

public static class InitializeAdministrator
{
    public static async Task RunAsync(
        ApplicationDbContext db,
        IPasswordService passwordService)
    {
        if (await db.Users.AnyAsync())
        {
            Console.WriteLine("Initialization stopped: user accounts already exist.");
            return;
        }

        var role = await db.Roles
            .SingleOrDefaultAsync(r => r.RoleName == SystemRoles.Administrator);

        if (role == null)
        {
            Console.WriteLine("Administrator role was not found.");
            return;
        }

        Console.Write("Administrator username: ");
        var username = Console.ReadLine()?.Trim();

        Console.Write("Administrator email: ");
        var email = Console.ReadLine()?.Trim();

        Console.Write("Administrator password: ");
        var password = ReadPassword();

        if (string.IsNullOrWhiteSpace(username) ||
            username.Length < 3 || username.Length > 50)
        {
            Console.WriteLine("Invalid username.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            email.Length > 150 ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                .IsValid(email))
        {
            Console.WriteLine("Invalid email.");
            return;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 10)
        {
            Console.WriteLine("Password must contain at least 10 characters.");
            return;
        }

        var user = new User
        {
            RoleID = role.RoleID,
            Username = username,
            Email = email,
            PasswordHash = passwordService.Hash(password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        Console.WriteLine();
        Console.WriteLine("Administrator account created successfully.");
        Console.WriteLine($"User ID: {user.UserID}");
        Console.WriteLine($"Username: {user.Username}");
        Console.WriteLine("Keep your password secure.");
    }

    private static string ReadPassword()
    {
        var password = new System.Text.StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                    password.Length--;

                continue;
            }

            if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
        }

        return password.ToString();
    }
}
