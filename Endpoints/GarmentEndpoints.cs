using ClothesManager.Api.Contracts;
using ClothesManager.Api.Data;
using ClothesManager.Api.Models;
using ClothesManager.Api.Services;
using ClothesManager.Api.Utilities;
using ClothesManager.Api.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothesManager.Api.Endpoints;

public static class GarmentEndpoints
{
    public static void MapGarmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/residents/{id}/garments", async Task<IResult> (
            string id, [FromForm] CreateGarmentFormRequest form, HttpRequest request,
            AppDbContext db, PhotoStorage photos, CancellationToken ct) =>
        {
            if (!PublicIds.TryParseResident(id, out var residentId))
                return InvalidResidentId();

            var status = request.Form.ContainsKey("status")
                ? form.Status ?? string.Empty
                : GarmentStatus.Stored;
            var errors = ApiValidation.Garment(form.Name, form.Category, form.Note, status);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var photoCheck = await photos.CheckAsync(form.Photo, ct);
            if (PhotoError(photoCheck) is { } photoError) return photoError;

            var resident = await db.Residents.SingleOrDefaultAsync(r => r.Id == residentId, ct);
            if (resident is null)
                return Results.Problem(statusCode: 404, title: "入居者が見つかりません。");

            string? filename = null;
            if (form.Photo is not null)
                filename = await photos.SaveAsync(form.Photo, photoCheck.ContentType!, ct);

            var now = DateTime.UtcNow;
            var garment = new Garment
            {
                ResidentId = resident.Id,
                Resident = resident,
                Name = form.Name.Trim(),
                Category = form.Category.Trim(),
                Note = NormalizeNote(form.Note),
                PhotoFilename = filename,
                Status = status,
                CreatedAtUtc = now
            };
            garment.Events.Add(new GarmentEvent
            {
                FromStatus = null,
                ToStatus = garment.Status,
                ChangedAtUtc = now
            });
            db.Garments.Add(garment);
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch
            {
                photos.Delete(filename);
                throw;
            }

            var response = ToDetail(garment);
            return Results.Created($"/api/garments/{response.Id}", response);
        });

        app.MapGet("/api/garments/{id}", async Task<IResult> (
            string id, AppDbContext db, CancellationToken ct) =>
        {
            if (!PublicIds.TryParseGarment(id, out var garmentId)) return InvalidGarmentId();
            var garment = await LoadGarment(db, garmentId, ct);
            return garment is null
                ? Results.Problem(statusCode: 404, title: "衣類が見つかりません。")
                : Results.Ok(ToDetail(garment));
        });

        app.MapPatch("/api/garments/{id}", async Task<IResult> (
            string id, [FromForm] EditGarmentFormRequest form,
            AppDbContext db, PhotoStorage photos, ILogger<PhotoStorage> logger,
            CancellationToken ct) =>
        {
            if (!PublicIds.TryParseGarment(id, out var garmentId)) return InvalidGarmentId();
            var errors = ApiValidation.Garment(form.Name, form.Category, form.Note, null);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var photoCheck = await photos.CheckAsync(form.Photo, ct);
            if (PhotoError(photoCheck) is { } photoError) return photoError;

            var garment = await LoadGarment(db, garmentId, ct);
            if (garment is null)
                return Results.Problem(statusCode: 404, title: "衣類が見つかりません。");

            var oldFilename = garment.PhotoFilename;
            string? newFilename = null;
            if (form.Photo is not null)
                newFilename = await photos.SaveAsync(form.Photo, photoCheck.ContentType!, ct);

            garment.Name = form.Name.Trim();
            garment.Category = form.Category.Trim();
            garment.Note = NormalizeNote(form.Note);
            if (newFilename is not null) garment.PhotoFilename = newFilename;
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch
            {
                photos.Delete(newFilename);
                throw;
            }

            if (newFilename is not null)
            {
                try { photos.Delete(oldFilename); }
                catch (IOException ex) { logger.LogWarning(ex, "Failed to remove replaced photo"); }
            }
            return Results.Ok(ToDetail(garment));
        });

        app.MapPost("/api/garments/{id}/status", async Task<IResult> (
            string id, ChangeGarmentStatusRequest request, AppDbContext db, CancellationToken ct) =>
        {
            if (!PublicIds.TryParseGarment(id, out var garmentId)) return InvalidGarmentId();
            var errors = ApiValidation.Status(request);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var garment = await LoadGarment(db, garmentId, ct);
            if (garment is null)
                return Results.Problem(statusCode: 404, title: "衣類が見つかりません。");

            if (garment.Status != request.Status)
            {
                var oldStatus = garment.Status;
                garment.Status = request.Status;
                garment.Events.Add(new GarmentEvent
                {
                    FromStatus = oldStatus,
                    ToStatus = request.Status,
                    ChangedAtUtc = DateTime.UtcNow
                });
                await db.SaveChangesAsync(ct);
            }
            return Results.Ok(ToDetail(garment));
        });

        app.MapGet("/api/garments/{id}/photo", async Task<IResult> (
            string id, AppDbContext db, PhotoStorage photos, CancellationToken ct) =>
        {
            if (!PublicIds.TryParseGarment(id, out var garmentId)) return InvalidGarmentId();
            var filename = await db.Garments.AsNoTracking()
                .Where(g => g.Id == garmentId)
                .Select(g => g.PhotoFilename)
                .SingleOrDefaultAsync(ct);
            if (filename is null)
                return Results.Problem(statusCode: 404, title: "写真が見つかりません。");
            var path = photos.GetPath(filename);
            var contentType = PhotoStorage.GetContentType(filename);
            if (path is null || contentType is null || !File.Exists(path))
                return Results.Problem(statusCode: 404, title: "写真が見つかりません。");
            return Results.File(path, contentType);
        });
    }

    private static Task<Garment?> LoadGarment(AppDbContext db, int id, CancellationToken ct) =>
        db.Garments.Include(g => g.Resident).Include(g => g.Events)
            .SingleOrDefaultAsync(g => g.Id == id, ct);

    private static GarmentDetailResponse ToDetail(Garment garment)
    {
        var id = PublicIds.Garment(garment.Id);
        return new GarmentDetailResponse(
            id, garment.Name, garment.Category, garment.Note, garment.Status,
            garment.PhotoFilename is null ? null : $"/api/garments/{id}/photo",
            AsUtc(garment.CreatedAtUtc),
            new ResidentSummaryResponse(PublicIds.Resident(garment.Resident.Id), garment.Resident.Name),
            garment.Events.OrderByDescending(e => e.ChangedAtUtc).ThenByDescending(e => e.Id)
                .Select(e => new GarmentHistoryResponse(
                    e.FromStatus, e.ToStatus, AsUtc(e.ChangedAtUtc)))
                .ToArray());
    }

    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
    private static string? NormalizeNote(string? note) =>
        string.IsNullOrWhiteSpace(note) ? null : note.Trim();

    private static IResult? PhotoError(PhotoCheck check)
    {
        if (check.TooLarge)
            return Results.Problem(statusCode: 413, title: "写真は5 MiB以下にしてください。");
        if (check.Error is not null)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["photo"] = [check.Error] });
        return null;
    }

    private static IResult InvalidResidentId() => Results.ValidationProblem(new Dictionary<string, string[]>
    {
        ["id"] = ["R001形式の入居者IDを指定してください。"]
    });

    private static IResult InvalidGarmentId() => Results.ValidationProblem(new Dictionary<string, string[]>
    {
        ["id"] = ["G001形式の衣類IDを指定してください。"]
    });
}
