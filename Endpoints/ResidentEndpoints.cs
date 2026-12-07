using ClothesManager.Api.Contracts;
using ClothesManager.Api.Data;
using ClothesManager.Api.Models;
using ClothesManager.Api.Utilities;
using ClothesManager.Api.Validation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;

namespace ClothesManager.Api.Endpoints;

public static class ResidentEndpoints
{
    public static void MapResidentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/residents", async Task<IResult> (
            HttpContext context, IAntiforgery antiforgery, AppDbContext db, CancellationToken ct) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(context);
            context.Response.Headers["X-CSRF-TOKEN"] = tokens.RequestToken;
            context.Response.Headers.CacheControl = "no-store";

            var residents = await db.Residents.AsNoTracking()
                .OrderBy(r => r.Id)
                .Select(r => new ResidentListItemResponse(
                    PublicIds.Resident(r.Id), r.Name, r.Garments.Count))
                .ToListAsync(ct);
            return Results.Ok(residents);
        });

        app.MapPost("/api/residents", async Task<IResult> (
            CreateResidentRequest request, AppDbContext db, CancellationToken ct) =>
        {
            var errors = ApiValidation.Resident(request);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var resident = new Resident
            {
                Name = request.Name.Trim(),
                Note = NormalizeNote(request.Note)
            };
            db.Residents.Add(resident);
            await db.SaveChangesAsync(ct);
            var response = new ResidentDetailResponse(
                PublicIds.Resident(resident.Id), resident.Name, resident.Note, []);
            return Results.Created($"/api/residents/{response.Id}", response);
        });

        app.MapGet("/api/residents/{id}", async Task<IResult> (
            string id, AppDbContext db, CancellationToken ct) =>
        {
            if (!PublicIds.TryParseResident(id, out var residentId))
                return InvalidId();

            var resident = await db.Residents.AsNoTracking()
                .Include(r => r.Garments)
                .SingleOrDefaultAsync(r => r.Id == residentId, ct);
            if (resident is null)
                return Results.Problem(statusCode: 404, title: "入居者が見つかりません。");

            var garments = resident.Garments.OrderBy(g => g.Id)
                .Select(g => new GarmentSummaryResponse(
                    PublicIds.Garment(g.Id), g.Name, g.Category, g.Status,
                    g.PhotoFilename is null ? null : $"/api/garments/{PublicIds.Garment(g.Id)}/photo"))
                .ToArray();
            return Results.Ok(new ResidentDetailResponse(
                PublicIds.Resident(resident.Id), resident.Name, resident.Note, garments));
        });
    }

    private static string? NormalizeNote(string? note) =>
        string.IsNullOrWhiteSpace(note) ? null : note.Trim();

    private static IResult InvalidId() => Results.ValidationProblem(new Dictionary<string, string[]>
    {
        ["id"] = ["R001形式の入居者IDを指定してください。"]
    });
}
