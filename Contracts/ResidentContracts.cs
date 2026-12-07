namespace ClothesManager.Api.Contracts;

// POST /api/residents の JSON ボディ
public sealed record CreateResidentRequest(string Name, string? Note);

// GET /api/residents の要素
public sealed record ResidentListItemResponse(
    string Id, string Name, int GarmentCount);

public sealed record ResidentSummaryResponse(string Id, string Name);

// GET /api/residents/{id} および POST /api/residents の返却値
public sealed record ResidentDetailResponse(
    string Id,
    string Name,
    string? Note,
    IReadOnlyList<GarmentSummaryResponse> Garments);
