using System.Text.RegularExpressions;
using ConferenceApi.Data;
using ConferenceApi.DTOs;
using ConferenceApi.Models;
using ConferenceApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class AuthEndpoints
{
    private static readonly Regex LoginRegex = new(@"^[A-Za-z0-9]{6,}$");
    private static readonly Regex FullNameRegex = new(@"^[А-Яа-яЁё\s]+$");
    private static readonly Regex PhoneRegex = new(@"^8\(\d{3}\)\d{3}-\d{2}-\d{2}$");
    private static readonly Regex EmailRegex = new(@"^[^\s]+@[^\s]+\.[^\s]+$");

    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth");

        auth.MapPost(
            "/register",
            async (
                RegisterRequest request,
                AppDbContext db,
                TokenService tokenService,
                IPasswordHasher<User> hasher
            ) =>
            {
                if (!LoginRegex.IsMatch(request.Login))
                    return Results.BadRequest(
                        new { message = "Логин: латиница и цифры, минимум 6 символов" }
                    );

                if (request.Password.Length < 8)
                    return Results.BadRequest(
                        new { message = "Пароль должен быть не менее 8 символов" }
                    );

                if (!FullNameRegex.IsMatch(request.FullName))
                    return Results.BadRequest(new { message = "ФИО: только кириллица и пробелы" });

                if (!PhoneRegex.IsMatch(request.Phone))
                    return Results.BadRequest(
                        new { message = "Телефон в формате 8(XXX)XXX-XX-XX" }
                    );

                if (!EmailRegex.IsMatch(request.Email))
                    return Results.BadRequest(new { message = "Некорректный формат email" });

                var loginExists = await db.Users.AnyAsync(u => u.Login == request.Login);
                if (loginExists)
                    return Results.Conflict(
                        new { message = "Пользователь с таким логином уже существует" }
                    );

                var user = new User
                {
                    Login = request.Login,
                    FullName = request.FullName,
                    Phone = request.Phone,
                    Email = request.Email,
                    RoleId = (int)UserRole.User,
                };
                user.PasswordHash = hasher.HashPassword(user, request.Password);

                db.Users.Add(user);
                await db.SaveChangesAsync();

                var roleName = ((UserRole)user.RoleId).ToString();
                var token = tokenService.GenerateToken(user, roleName);

                return Results.Ok(
                    new AuthResponse(token, user.Id, user.Login, user.FullName, roleName)
                );
            });

        auth.MapPost(
            "/login",
            async (
                LoginRequest request,
                AppDbContext db,
                TokenService tokenService,
                IPasswordHasher<User> hasher
            ) =>
            {
                var user = await db.Users.FirstOrDefaultAsync(u => u.Login == request.Login);
                if (user is null)
                    return Results.Unauthorized();

                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
                if (result == PasswordVerificationResult.Failed)
                    return Results.Unauthorized();

                var roleName = ((UserRole)user.RoleId).ToString();
                var token = tokenService.GenerateToken(user, roleName);

                return Results.Ok(
                    new AuthResponse(token, user.Id, user.Login, user.FullName, roleName)
                );
            });
    }
}
