
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ConferenceApi.Data;
using ConferenceApi.DTOs;
using ConferenceApi.Models;
using Microsoft.EntityFrameworkCore;

public static class ApplicationEndpoints
{
    public static void MapApplicationEndpoints(this WebApplication app)
    {
        var applications =
            app.MapGroup("/api/applications").RequireAuthorization();

        applications.MapPost(
            "/",
            async (
                CreateApplicationRequest request,
                ClaimsPrincipal userPrincipal,
                AppDbContext db
            ) =>
            {
                var userId =
                    int.Parse(userPrincipal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

                var room = await db.Rooms.FirstOrDefaultAsync(r =>
                    r.Id == request.RoomId
                );
                if (room is null)
                    return Results.BadRequest(new { message = "Помещение не найдено" });

                var paymentMethod = await
                    db.PaymentMethods.FirstOrDefaultAsync(p =>
                        p.Id == request.PaymentMethodId
                    );
                if (paymentMethod is null)
                    return Results.BadRequest(new { message = "Способ оплаты не найден" });

                var application = new Application
                {
                    UserId = userId,
                    RoomId = room.Id,
                    StartDate = request.StartDate,
                    PaymentMethodId = paymentMethod.Id,
                    StatusId = (int)ApplicationStatus.New,
                };
                db.Applications.Add(application);
                await db.SaveChangesAsync();

                return Results.Created(
                    $"/api/applications/{application.Id}",
                    new ApplicationResponse(
                        application.Id,
                        room.Name,
                        application.StartDate,
                        paymentMethod.Name,
                        ApplicationStatus.New.ToString(),
                        null
                    )
                );
            });

        applications.MapGet(
            "/my",
            async (ClaimsPrincipal userPrincipal, AppDbContext db) =>
            {
                var userId =
                    int.Parse(userPrincipal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

                var myApplications = await db
                    .Applications.Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.Id)
                    .Select(a => new ApplicationResponse(
                        a.Id,
                        a.Room.Name,
                        a.StartDate,
                        a.PaymentMethod.Name,
                        ((ApplicationStatus)a.StatusId).ToString(),
                        a.Reviews.Select(r => r.Feedback).FirstOrDefault()
                    ))
                    .ToListAsync();

                return Results.Ok(myApplications);
            });

        applications.MapPost("/{id:int}/review", async (
            int id,
            CreateReviewRequest request,
            ClaimsPrincipal userPrincipal,
            AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Feedback))
                return Results.BadRequest(new { message = "Отзыв не может быть пустым" });

            var userId =
                int.Parse(userPrincipal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var application = await db.Applications.FirstOrDefaultAsync(a =>
                a.Id == id
            );
            if (application is null)
                return Results.NotFound(new { message = "Заявка не найдена" });

            if (application.UserId != userId)
                return Results.Json(
                    new { message = "Нельзя оставить отзыв к чужой заявке" },
                    statusCode: StatusCodes.Status403Forbidden
                );

            if (application.StatusId != (int)ApplicationStatus.Completed)
                return Results.BadRequest(new { message = "Отзыв доступен только после завершения мероприятия" });

            var alreadyReviewed = await db.Reviews.AnyAsync(r =>
                r.ApplicationId == id
            );
            if (alreadyReviewed)
                return Results.Conflict(new { message = "Отзыв уже оставлен для этой заявки" });

            var review = new Review
            {
                ApplicationId = id,
                Feedback = request.Feedback,
                CreatedAt = DateTime.UtcNow
            };
            db.Reviews.Add(review);
            await db.SaveChangesAsync();

            return Results.Created(
                $"/api/applications/{id}/review",
                new { id = review.Id, feedback = review.Feedback });
        });
    }
}
