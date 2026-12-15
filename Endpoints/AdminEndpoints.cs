using ConferenceApi.Data;
using ConferenceApi.DTOs;
using ConferenceApi.Models;
using Microsoft.EntityFrameworkCore;


public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        var admin = app.MapGroup("/api/admin")
            .RequireAuthorization(policy =>
                policy.RequireRole(nameof(UserRole.Admin)));

        admin.MapGet("/applications", async (AppDbContext db) =>
        {
            var applications = await db.Applications
                .Select(a => new AdminApplicationResponse(
                    a.Id,
                    a.User.Login,
                    a.User.FullName,
                    a.Room.Name,
                    a.StartDate,
                    a.PaymentMethod.Name,
                    ((ApplicationStatus)a.StatusId).ToString()))
                .ToListAsync();

            return Results.Ok(applications);
        });

        admin.MapPatch("/applications/{id:int}/status", async (
            int id,
            UpdateApplicationStatusRequest request,
            AppDbContext db) =>
        {
            if (!Enum.TryParse<ApplicationStatus>(request.Status,
                    ignoreCase: true, out var newStatus)
                || newStatus == ApplicationStatus.New)
            {
                return Results.BadRequest(new
                {
                    message = "Статус должен быть EventScheduled или Completed"
                });
            }

            var application = await db.Applications.FindAsync(id);
            if (application is null)
                return Results.NotFound(new { message = "Заявка не найдена" });

            application.StatusId = (int)newStatus;
            await db.SaveChangesAsync();

            return Results.Ok(new
            {
                message = "Статус обновлён",
                status = newStatus.ToString()
            });
        });
    }
}
