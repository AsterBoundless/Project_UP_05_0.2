using ConferenceApi.Data;
using ConferenceApi.DTOs;
using Microsoft.EntityFrameworkCore;


public static class DictionaryEndpoints
{
    public static void MapDictionaryEndpoints(this WebApplication app)
    {
        app.MapGet("/api/rooms", async (AppDbContext db) =>
        {
            var rooms = await db.Rooms
                .OrderBy(r => r.Id)
                .Select(r => new DictionaryItem(r.Id, r.Name))
                .ToListAsync();

            return Results.Ok(rooms);
        });

        app.MapGet("/api/payment-methods", async (AppDbContext db) =>
        {
            var paymentMethods = await db.PaymentMethods
                .OrderBy(p => p.Id)
                .Select(p => new DictionaryItem(p.Id, p.Name))
                .ToListAsync();

            return Results.Ok(paymentMethods);
        });
    }
}
